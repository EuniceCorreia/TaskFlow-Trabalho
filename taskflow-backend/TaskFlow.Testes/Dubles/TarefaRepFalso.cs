using TaskFlow.Dominio.Classe;
using TaskFlow.Dominio.IRep;

namespace TaskFlow.Testes.Dubles;

/// <summary>
/// Repositório em memória para os testes: guarda uma única tarefa e conta
/// quantas vezes a aplicação pediu para atualizar e salvar.
/// </summary>
public sealed class TarefaRepFalso : ITarefaRep
{
    private readonly Tarefa? _tarefa;

    public TarefaRepFalso(Tarefa? tarefa = null)
    {
        _tarefa = tarefa;
    }

    public int ChamadasAtualizar { get; private set; }
    public int ChamadasSalvar { get; private set; }

    public Task<Tarefa?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_tarefa);
    }

    public Task<IReadOnlyList<Tarefa>> ListarAsync(EnumStatusTarefa? status, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Tarefa> tarefas = _tarefa is null ? [] : [_tarefa];
        return Task.FromResult(tarefas);
    }

    public Task AdicionarAsync(Tarefa tarefa, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public void Atualizar(Tarefa tarefa)
    {
        ChamadasAtualizar++;
    }

    public void Remover(Tarefa tarefa)
    {
    }

    public Task<bool> ExisteTituloNaDisciplinaAsync(string titulo, string disciplina, int? ignorarId = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        ChamadasSalvar++;
        return Task.CompletedTask;
    }
}
