using BemEstarAgenda.DTOs;

namespace BemEstarAgenda.ViewModels;

public class LoginViewModel
{
    public string? Email { get; set; }
    public string? Senha { get; set; }
    public string? Erro { get; set; }
}

public class CadastroViewModel
{
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public string? Senha { get; set; }
    public List<int> EspecialidadesIds { get; set; } = new();
    public List<EspecialidadeResponse> Especialidades { get; set; } = new();
    public string? Erro { get; set; }
}

public class RecuperarViewModel
{
    public string? Email { get; set; }
    public string? Codigo { get; set; }
    public string? NovaSenha { get; set; }
    public bool CodigoEnviado { get; set; }
    public string? Aviso { get; set; }
    public string? Erro { get; set; }
}

public class PerfilViewModel
{
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public string? SenhaAtual { get; set; }
    public string? NovaSenha { get; set; }
    public List<int> EspecialidadesIds { get; set; } = new();
    public List<EspecialidadeResponse> Especialidades { get; set; } = new();
    public string? Erro { get; set; }
}

public class AgendamentosViewModel
{
    public string Modo { get; set; } = "dia";
    public DateTime Data { get; set; } = DateTime.Today;
    public List<AgendamentoResponse> Itens { get; set; } = new();
    public List<ClienteResponse> Clientes { get; set; } = new();
    public List<ServicoResponse> Servicos { get; set; } = new();
    public string? Erro { get; set; }
}

public class ClientesViewModel
{
    public string? Busca { get; set; }
    public List<ClienteResponse> Itens { get; set; } = new();
    public string? Nome { get; set; }
    public string? Telefone { get; set; }
    public string? Observacoes { get; set; }
    public string? Erro { get; set; }
}

public class ServicosViewModel
{
    public List<EspecialidadeResponse> Opcoes { get; set; } = new();
    public List<ServicoResponse> Itens { get; set; } = new();
    public string? Erro { get; set; }
}