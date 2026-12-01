using TaskFlow.Aplicacao.Observadores;
using TaskFlow.Dominio.Classe;
using TaskFlow.Dominio.Observadores;

namespace TaskFlow.Testes.Dubles;

/// <summary>
/// Gerenciador de notificações para os testes: em vez de avisar os observadores,
/// só anota quais eventos foram disparados.
/// </summary>
public sealed class GerenciadorNotificacoesFalso : IGerenciadorNotificacoes
{
    public List<EventoTarefa> EventosNotificados { get; } = [];

    public void Registrar(IObservadorTarefa observador)
    {
    }

    public void Remover(IObservadorTarefa observador)
    {
    }

    public void Notificar(Tarefa tarefa, EventoTarefa evento)
    {
        EventosNotificados.Add(evento);
    }
}
