namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface ICorreoSender
{
    Task SendBienvenidaAsync(string correoDestino, string nombreUsuario, CancellationToken cancellationToken = default);
}
