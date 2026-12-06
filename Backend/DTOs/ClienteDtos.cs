namespace BemEstarAgenda.DTOs;

public record ClienteRequest(string? Nome, string? Telefone, string? Observacoes);

public record ClienteResponse(int Id, string Nome, string Telefone, string? Observacoes);
