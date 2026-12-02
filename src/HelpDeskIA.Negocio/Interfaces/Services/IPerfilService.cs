using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface IPerfilService
{
    Task<PerfilInfo?> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        int usuarioId,
        string nombreUsuario,
        string? fotoNombreArchivo,
        string? fotoContentType,
        byte[]? fotoContenido,
        CancellationToken cancellationToken = default);
}
