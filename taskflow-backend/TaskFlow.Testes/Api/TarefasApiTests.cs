using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaskFlow.Aplicacao.DTOs;
using TaskFlow.Dominio.Classe;

namespace TaskFlow.Testes.Api;

/// <summary>
/// Testes de integração da rota /api/tarefas: chamam a API como o frontend chama
/// e fixam os códigos HTTP e as respostas antes da refatoração do smell S05
/// (Middle Man: TarefaFacade).
/// </summary>
public class TarefasApiTests : IClassFixture<TaskFlowApiFactory>
{
    private const string Rota = "/api/tarefas";

    private static readonly JsonSerializerOptions OpcoesJson = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly HttpClient _cliente;

    public TarefasApiTests(TaskFlowApiFactory fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    // Título único em cada teste, porque a regra de negócio proíbe título repetido na mesma disciplina.
    private static object NovaTarefa(string? titulo = null, string disciplina = "Engenharia de Software")
    {
        return new
        {
            titulo = titulo ?? $"Tarefa {Guid.NewGuid()}",
            descricao = "Descrição de teste",
            disciplina,
            prioridade = "Alta",
            dataEntrega = new DateTime(2026, 12, 15),
        };
    }

    private async Task<TarefaDto> CriarTarefa()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, NovaTarefa());
        resposta.EnsureSuccessStatusCode();
        return (await resposta.Content.ReadFromJsonAsync<TarefaDto>(OpcoesJson))!;
    }

    private async Task<TarefaDto> LerTarefa(HttpResponseMessage resposta)
    {
        return (await resposta.Content.ReadFromJsonAsync<TarefaDto>(OpcoesJson))!;
    }

    [Fact]
    public async Task Post_TarefaValida_Retorna201ComLocationETarefaPendente()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, NovaTarefa(titulo: "Relatório final"));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var tarefa = await LerTarefa(resposta);
        Assert.Equal("Relatório final", tarefa.Titulo);
        Assert.Equal(EnumStatusTarefa.Pendente, tarefa.Status);
        Assert.EndsWith($"{Rota}/{tarefa.Id}", resposta.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_TituloRepetidoNaMesmaDisciplina_Retorna400()
    {
        var titulo = $"Duplicada {Guid.NewGuid()}";
        await _cliente.PostAsJsonAsync(Rota, NovaTarefa(titulo));

        var resposta = await _cliente.PostAsJsonAsync(Rota, NovaTarefa(titulo));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Post_TituloVazio_Retorna400()
    {
        var resposta = await _cliente.PostAsJsonAsync(Rota, NovaTarefa(titulo: " "));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task GetPorId_TarefaExistente_Retorna200ComATarefa()
    {
        var criada = await CriarTarefa();

        var resposta = await _cliente.GetAsync($"{Rota}/{criada.Id}");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(criada.Titulo, (await LerTarefa(resposta)).Titulo);
    }

    [Fact]
    public async Task GetPorId_TarefaInexistente_Retorna404()
    {
        var resposta = await _cliente.GetAsync($"{Rota}/999999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?status=Pendente")]
    [InlineData("?ordenacao=PorData")]
    [InlineData("?ordenacao=PorPrioridade")]
    [InlineData("?ordenacao=PorTitulo")]
    [InlineData("?ordenacao=ApenasAtrasadas")]
    [InlineData("?ordenacao=ApenasConcluidas")]
    public async Task Listar_ComFiltrosEOrdenacoes_Retorna200(string consulta)
    {
        await CriarTarefa();

        var resposta = await _cliente.GetAsync(Rota + consulta);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Listar_FiltroPausada_RetornaSoTarefasPausadas()
    {
        var criada = await CriarTarefa();
        await _cliente.PatchAsync($"{Rota}/{criada.Id}/pausar", null);

        var tarefas = await _cliente.GetFromJsonAsync<List<TarefaDto>>($"{Rota}?status=Pausada", OpcoesJson);

        Assert.Contains(tarefas!, t => t.Id == criada.Id);
        Assert.All(tarefas!, t => Assert.Equal(EnumStatusTarefa.Pausada, t.Status));
    }

    [Fact]
    public async Task Put_TarefaExistente_Retorna200ComDadosAtualizados()
    {
        var criada = await CriarTarefa();

        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/{criada.Id}", NovaTarefa(titulo: $"Atualizada {Guid.NewGuid()}"));

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.StartsWith("Atualizada", (await LerTarefa(resposta)).Titulo);
    }

    [Fact]
    public async Task Put_TarefaInexistente_Retorna404()
    {
        var resposta = await _cliente.PutAsJsonAsync($"{Rota}/999999", NovaTarefa());

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Delete_TarefaExistente_Retorna204EDepoisNaoEncontra()
    {
        var criada = await CriarTarefa();

        var resposta = await _cliente.DeleteAsync($"{Rota}/{criada.Id}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _cliente.GetAsync($"{Rota}/{criada.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_TarefaInexistente_Retorna404()
    {
        var resposta = await _cliente.DeleteAsync($"{Rota}/999999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Patch_CicloCompletoDeTransicoes_AtualizaOStatusEmCadaPasso()
    {
        var criada = await CriarTarefa();

        var pausada = await LerTarefa(await _cliente.PatchAsync($"{Rota}/{criada.Id}/pausar", null));
        var retomada = await LerTarefa(await _cliente.PatchAsync($"{Rota}/{criada.Id}/retomar", null));
        var concluida = await LerTarefa(await _cliente.PatchAsync($"{Rota}/{criada.Id}/concluir", null));
        var reaberta = await LerTarefa(await _cliente.PatchAsync($"{Rota}/{criada.Id}/reabrir", null));

        Assert.Equal(EnumStatusTarefa.Pausada, pausada.Status);
        Assert.Equal(EnumStatusTarefa.Pendente, retomada.Status);
        Assert.Equal(EnumStatusTarefa.Concluida, concluida.Status);
        Assert.Equal(EnumStatusTarefa.Pendente, reaberta.Status);
    }

    [Theory]
    [InlineData("pausar")]
    [InlineData("retomar")]
    [InlineData("concluir")]
    [InlineData("reabrir")]
    public async Task Patch_TarefaInexistente_Retorna404(string transicao)
    {
        var resposta = await _cliente.PatchAsync($"{Rota}/999999/{transicao}", null);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Theory]
    [InlineData("retomar")]
    [InlineData("reabrir")]
    public async Task Patch_TransicaoInvalidaParaTarefaPendente_Retorna400(string transicao)
    {
        var criada = await CriarTarefa();

        var resposta = await _cliente.PatchAsync($"{Rota}/{criada.Id}/{transicao}", null);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }
}
