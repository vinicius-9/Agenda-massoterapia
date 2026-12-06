namespace BemEstarAgenda.Exceptions;


public class RegraNegocioException(string mensagem, int status = StatusCodes.Status400BadRequest) : Exception(mensagem)
{
    public int Status { get; } = status;

    public static void Se(bool condicao, string mensagem, int status = StatusCodes.Status400BadRequest)
    {
        if (condicao) throw new RegraNegocioException(mensagem, status);
    }
}
