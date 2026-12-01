using TaskFlow.Aplicacao;
using TaskFlow.Aplicacao.Aplic;
using TaskFlow.Aplicacao.DTOs;
using TaskFlow.Dominio.Classe;
using TaskFlow.Dominio.Excecoes;
using TaskFlow.Dominio.Observadores;
using TaskFlow.Dominio.Serv;
using TaskFlow.Testes.Dubles;

namespace TaskFlow.Testes.Aplicacao;

/// <summary>
/// Testes de caracterização das transições de status do TarefaAplic
/// (Pausar, Retomar, Concluir e Reabrir). Eles fixam o comportamento atual
/// antes da refatoração do smell S01 (Duplicate Code).
/// </summary>
public class TarefaAplicTransicoesTests
{
    private const int IdQualquer = 1;

    private readonly GerenciadorNotificacoesFalso _notificacoes = new();

    private static Tarefa NovaTarefaPendente()
    {
        return new Tarefa("Trabalho final", "Refatorar o TaskFlow", "Engenharia de Software", EnumPrioridadeTarefa.Alta, new DateTime(2026, 12, 15));
    }

    private static Tarefa NovaTarefaPausada()
    {
        var tarefa = NovaTarefaPendente();
        tarefa.Pausar();
        return tarefa;
    }

    private static Tarefa NovaTarefaConcluida()
    {
        var tarefa = NovaTarefaPendente();
        tarefa.Concluir();
        return tarefa;
    }

    private TarefaAplic CriarAplicacao(TarefaRepFalso repositorio)
    {
        return new TarefaAplic(repositorio, new TarefaServ(repositorio), new MapperTarefa(), _notificacoes);
    }

    private static Task<TarefaDto?> Executar(TarefaAplic aplicacao, string transicao)
    {
        return transicao switch
        {
            "pausar" => aplicacao.PausarAsync(IdQualquer),
            "retomar" => aplicacao.RetomarAsync(IdQualquer),
            "concluir" => aplicacao.ConcluirAsync(IdQualquer),
            "reabrir" => aplicacao.ReabrirAsync(IdQualquer),
            _ => throw new ArgumentOutOfRangeException(nameof(transicao)),
        };
    }

    [Fact]
    public async Task PausarAsync_TarefaPendente_PausaSalvaENotificaPausada()
    {
        var repositorio = new TarefaRepFalso(NovaTarefaPendente());

        var resultado = await CriarAplicacao(repositorio).PausarAsync(IdQualquer);

        Assert.NotNull(resultado);
        Assert.Equal(EnumStatusTarefa.Pausada, resultado.Status);
        Assert.Equal(1, repositorio.ChamadasAtualizar);
        Assert.Equal(1, repositorio.ChamadasSalvar);
        Assert.Equal([EventoTarefa.Pausada], _notificacoes.EventosNotificados);
    }

    [Fact]
    public async Task RetomarAsync_TarefaPausada_VoltaParaPendenteESalvaSemNotificar()
    {
        var repositorio = new TarefaRepFalso(NovaTarefaPausada());

        var resultado = await CriarAplicacao(repositorio).RetomarAsync(IdQualquer);

        Assert.NotNull(resultado);
        Assert.Equal(EnumStatusTarefa.Pendente, resultado.Status);
        Assert.Equal(1, repositorio.ChamadasAtualizar);
        Assert.Equal(1, repositorio.ChamadasSalvar);
        Assert.Empty(_notificacoes.EventosNotificados);
    }

    [Fact]
    public async Task ConcluirAsync_TarefaPendente_ConcluiSalvaENotificaConcluida()
    {
        var repositorio = new TarefaRepFalso(NovaTarefaPendente());

        var resultado = await CriarAplicacao(repositorio).ConcluirAsync(IdQualquer);

        Assert.NotNull(resultado);
        Assert.Equal(EnumStatusTarefa.Concluida, resultado.Status);
        Assert.Equal(1, repositorio.ChamadasAtualizar);
        Assert.Equal(1, repositorio.ChamadasSalvar);
        Assert.Equal([EventoTarefa.Concluida], _notificacoes.EventosNotificados);
    }

    [Fact]
    public async Task ReabrirAsync_TarefaConcluida_VoltaParaPendenteESalvaSemNotificar()
    {
        var repositorio = new TarefaRepFalso(NovaTarefaConcluida());

        var resultado = await CriarAplicacao(repositorio).ReabrirAsync(IdQualquer);

        Assert.NotNull(resultado);
        Assert.Equal(EnumStatusTarefa.Pendente, resultado.Status);
        Assert.Equal(1, repositorio.ChamadasAtualizar);
        Assert.Equal(1, repositorio.ChamadasSalvar);
        Assert.Empty(_notificacoes.EventosNotificados);
    }

    [Theory]
    [InlineData("pausar")]
    [InlineData("retomar")]
    [InlineData("concluir")]
    [InlineData("reabrir")]
    public async Task Transicao_TarefaInexistente_RetornaNullSemSalvarNemNotificar(string transicao)
    {
        var repositorio = new TarefaRepFalso(tarefa: null);

        var resultado = await Executar(CriarAplicacao(repositorio), transicao);

        Assert.Null(resultado);
        Assert.Equal(0, repositorio.ChamadasAtualizar);
        Assert.Equal(0, repositorio.ChamadasSalvar);
        Assert.Empty(_notificacoes.EventosNotificados);
    }

    [Theory]
    [InlineData("retomar", "A tarefa ainda nao esta pausada.")]
    [InlineData("reabrir", "A tarefa ja esta pendente.")]
    public async Task Transicao_InvalidaParaTarefaPendente_LancaRegraDeNegocioSemSalvarNemNotificar(string transicao, string mensagem)
    {
        var repositorio = new TarefaRepFalso(NovaTarefaPendente());

        var excecao = await Assert.ThrowsAsync<RegraDeNegocioException>(() => Executar(CriarAplicacao(repositorio), transicao));

        Assert.Equal(mensagem, excecao.Message);
        Assert.Equal(0, repositorio.ChamadasAtualizar);
        Assert.Equal(0, repositorio.ChamadasSalvar);
        Assert.Empty(_notificacoes.EventosNotificados);
    }

    [Theory]
    [InlineData("pausar", "Nao e possivel pausar uma tarefa ja concluida.")]
    [InlineData("concluir", "A tarefa ja foi concluida.")]
    public async Task Transicao_InvalidaParaTarefaConcluida_LancaRegraDeNegocioSemSalvarNemNotificar(string transicao, string mensagem)
    {
        var repositorio = new TarefaRepFalso(NovaTarefaConcluida());

        var excecao = await Assert.ThrowsAsync<RegraDeNegocioException>(() => Executar(CriarAplicacao(repositorio), transicao));

        Assert.Equal(mensagem, excecao.Message);
        Assert.Equal(0, repositorio.ChamadasAtualizar);
        Assert.Equal(0, repositorio.ChamadasSalvar);
        Assert.Empty(_notificacoes.EventosNotificados);
    }
}
