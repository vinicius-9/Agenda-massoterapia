namespace BemEstarAgenda.Entities;

public class Especialidade
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int DuracaoPadrao { get; set; }
    public decimal PrecoPadrao { get; set; }
}
