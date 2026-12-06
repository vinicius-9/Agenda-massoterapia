namespace BemEstarAgenda.Entities;

public class Servico
{
    public int Id { get; set; }
    public int TerapeutaId { get; set; }
    public int EspecialidadeId { get; set; }
    public Especialidade Especialidade { get; set; } = null!;
    public int DuracaoMinutos { get; set; }
    public decimal Preco { get; set; }
}
