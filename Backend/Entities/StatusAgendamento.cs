namespace BemEstarAgenda.Entities;

public static class StatusAgendamento
{
    public const string Pendente = "pendente";
    public const string Confirmado = "confirmado";
    public const string Concluido = "concluido";
    public const string Cancelado = "cancelado";

    public static readonly HashSet<string> Validos = [Pendente, Confirmado, Concluido, Cancelado];
}
