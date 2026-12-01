using TaskFlow.Dominio.Classe;

namespace TaskFlow.Aplicacao.DTOs
{
    // Dados de uma tarefa enviados pelo cliente, comuns à criação e à atualização.
    public abstract class TarefaDadosDto
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Disciplina { get; set; }
        public EnumPrioridadeTarefa Prioridade { get; set; }
        public DateTime DataEntrega { get; set; }
    }
}
