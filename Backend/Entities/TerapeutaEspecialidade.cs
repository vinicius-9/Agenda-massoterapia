namespace BemEstarAgenda.Entities;

public class TerapeutaEspecialidade
{
    public int TerapeutaId { get; set; }
    public Terapeuta Terapeuta { get; set; } = null!;
    public int EspecialidadeId { get; set; }
    public Especialidade Especialidade { get; set; } = null!;
}
