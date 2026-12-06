namespace BemEstarAgenda.DTOs;

public record AgendamentoRequest(int ClienteId, int ServicoId, DateTime? DataHora);

public record StatusRequest(string? Status);

public record AgendamentoResponse(
    int Id,
    int ClienteId,
    string ClienteNome,
    int ServicoId,
    string ServicoNome,
    int DuracaoMinutos,
    DateTime DataHora,
    string Status);
