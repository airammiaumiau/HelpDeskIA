using System.Net;
using System.Net.Mail;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Web.Services;

public sealed class CorreoSenderGmail(IConfiguration configuration, ILogger<CorreoSenderGmail> logger) : ICorreoSender
{
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<CorreoSenderGmail> _logger = logger;

    public async Task SendBienvenidaAsync(string correoDestino, string nombreUsuario, CancellationToken cancellationToken = default)
    {
        string remitente = _configuration["Correo:Gmail:Remitente"] ?? string.Empty;
        string contrasena = _configuration["Correo:Gmail:ContrasenaAplicacion"] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(remitente) || string.IsNullOrWhiteSpace(contrasena))
        {
            _logger.LogWarning("No se envió el correo de bienvenida a {Correo}: faltan las credenciales Gmail configuradas.", correoDestino);
            return;
        }

        using SmtpClient smtp = new("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(remitente, contrasena)
        };

        using MailMessage mensaje = new(remitente, correoDestino)
        {
            Subject = "Bienvenido a HelpDeskIA",
            Body = $"Hola {nombreUsuario},\n\nTu cuenta en HelpDeskIA fue creada correctamente. Ya puedes iniciar sesión y personalizar tu perfil.\n\nEquipo HelpDeskIA",
            IsBodyHtml = false
        };

        try
        {
            await smtp.SendMailAsync(mensaje, cancellationToken);
            _logger.LogInformation("Correo de bienvenida enviado a {Correo}", correoDestino);
        }
        catch (Exception exception) when (exception is SmtpException or InvalidOperationException)
        {
            _logger.LogError(exception, "No fue posible enviar el correo de bienvenida a {Correo}", correoDestino);
        }
    }
}
