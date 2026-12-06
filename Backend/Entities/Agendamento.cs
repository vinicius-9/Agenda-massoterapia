namespace BemEstarAgenda.Entities;

public class Agendamento
{
    public int Id { get; set; }
    public int TerapeutaId { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int ServicoId { get; set; }
    public Servico Servico { get; set; } = null!;
    public DateTime DataHora { get; set; }
    public string Status { get; set; } = StatusAgendamento.Pendente;
}
