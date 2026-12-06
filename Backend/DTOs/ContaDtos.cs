namespace BemEstarAgenda.DTOs;

public record LoginRequest(string? Email, string? Senha);

public record CadastroRequest(string? Nome, string? Email, string? Senha, List<int>? EspecialidadesIds);

public record SolicitarCodigoRequest(string? Email);

public record RecuperarRequest(string? Email, string? Codigo, string? NovaSenha);

public record PerfilRequest(string? Nome, List<int>? EspecialidadesIds, string? SenhaAtual, string? NovaSenha);

public record PerfilResponse(int Id, string Nome, string Email, List<int> EspecialidadesIds);

public record EspecialidadeResponse(int Id, string Nome, int DuracaoPadrao, decimal PrecoPadrao);