namespace BemEstarAgenda.Entities;

public class Terapeuta
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string SenhaHash { get; set; } = "";
    public string? CodigoRecuperacaoHash { get; set; }
    public DateTime? CodigoRecuperacaoExpira { get; set; }
    public int CodigoRecuperacaoTentativas { get; set; }
    public List<TerapeutaEspecialidade> Especialidades { get; set; } = new();
}