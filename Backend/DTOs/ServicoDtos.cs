namespace BemEstarAgenda.DTOs;

public record ServicoRequest(int EspecialidadeId, int DuracaoMinutos, decimal Preco);

public record ServicoResponse(int Id, int EspecialidadeId, string Nome, int DuracaoMinutos, decimal Preco);
