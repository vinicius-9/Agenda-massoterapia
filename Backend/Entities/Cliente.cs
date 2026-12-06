namespace BemEstarAgenda.Entities;

public class Cliente
{
    public int Id { get; set; }
    public int TerapeutaId { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string? Observacoes { get; set; }
}
