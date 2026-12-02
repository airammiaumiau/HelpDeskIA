using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Web.Services;

public sealed class AlmacenamientoArchivosLocal(IWebHostEnvironment environment) : IAlmacenamientoArchivos
{
    private static readonly string[] ExtensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
    private readonly IWebHostEnvironment _environment = environment;

    public async Task<string?> GuardarImagenPerfilAsync(
        int usuarioId,
        string nombreArchivo,
        string contentType,
        byte[] contenido,
        CancellationToken cancellationToken = default)
    {
        string extension = Path.GetExtension(nombreArchivo).ToLowerInvariant();
        if (!ExtensionesPermitidas.Contains(extension) || contenido.Length is 0 or > 2 * 1024 * 1024)
        {
            return null;
        }

        if (contentType is not ("image/jpeg" or "image/png" or "image/webp"))
        {
            return null;
        }

        string directorio = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
        Directory.CreateDirectory(directorio);
        string nombreSeguro = $"usuario-{usuarioId}-{Guid.NewGuid():N}{extension}";
        string rutaCompleta = Path.Combine(directorio, nombreSeguro);
        await File.WriteAllBytesAsync(rutaCompleta, contenido, cancellationToken);
        return $"/uploads/avatars/{nombreSeguro}";
    }

    public Task EliminarAsync(string rutaRelativa, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!rutaRelativa.StartsWith("/uploads/avatars/", StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        string nombreArchivo = Path.GetFileName(rutaRelativa);
        string rutaCompleta = Path.Combine(_environment.WebRootPath, "uploads", "avatars", nombreArchivo);
        if (File.Exists(rutaCompleta))
        {
            File.Delete(rutaCompleta);
        }

        return Task.CompletedTask;
    }
}
