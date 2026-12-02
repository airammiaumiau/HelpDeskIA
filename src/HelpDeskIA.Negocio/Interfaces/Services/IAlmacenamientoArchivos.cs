namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface IAlmacenamientoArchivos
{
    Task<string?> GuardarImagenPerfilAsync(
        int usuarioId,
        string nombreArchivo,
        string contentType,
        byte[] contenido,
        CancellationToken cancellationToken = default);

    Task EliminarAsync(string rutaRelativa, CancellationToken cancellationToken = default);
}
