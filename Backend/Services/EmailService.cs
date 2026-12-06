using System.Net;
using System.Net.Mail;
using BemEstarAgenda.Exceptions;

namespace BemEstarAgenda.Services;

public record EmailConfig(string? Host, int Porta, string? Usuario, string? Senha, string? Remetente)
{
    public bool Completo =>
        !string.IsNullOrWhiteSpace(Host) &&
        !string.IsNullOrWhiteSpace(Usuario) &&
        !string.IsNullOrWhiteSpace(Senha) &&
        !string.IsNullOrWhiteSpace(Remetente);
}

public class EmailService(EmailConfig config, ILogger<EmailService> log)
{
    public async Task Enviar(string para, string assunto, string texto)
    {
        RegraNegocioException.Se(!config.Completo,
            "O envio de e-mail não está configurado no servidor.", StatusCodes.Status500InternalServerError);

        try
        {
            using var smtp = new SmtpClient(config.Host, config.Porta)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(config.Usuario, config.Senha)
            };
            await smtp.SendMailAsync(new MailMessage(config.Remetente!, para, assunto, texto));
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Falha ao enviar e-mail de recuperação");
            throw new RegraNegocioException(
                "Não foi possível enviar o e-mail agora. Tente novamente em instantes.",
                StatusCodes.Status500InternalServerError);
        }
    }
}