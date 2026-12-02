using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Negocio.Services;

public sealed class PerfilService(
    IPerfilRepository perfilRepository,
    IAlmacenamientoArchivos almacenamientoArchivos) : IPerfilService
{
    private readonly IPerfilRepository _perfilRepository = perfilRepository;
    private readonly IAlmacenamientoArchivos _almacenamientoArchivos = almacenamientoArchivos;

    public async Task<PerfilInfo?> GetByUsuarioIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        Usuario? usuario = await _perfilRepository.GetByIdAsync(usuarioId, cancellationToken);
        if (usuario is null)
        {
            return null;
        }

        return new PerfilInfo(
            string.IsNullOrWhiteSpace(usuario.NombreUsuarioVisible) ? usuario.Email ?? string.Empty : usuario.NombreUsuarioVisible,
            usuario.Email ?? string.Empty,
            usuario.FotoPerfilUrl,
            usuario.FechaCreacion);
    }

    public async Task<Result> UpdateAsync(
        int usuarioId,
        string nombreUsuario,
        string? fotoNombreArchivo,
        string? fotoContentType,
        byte[]? fotoContenido,
        CancellationToken cancellationToken = default)
    {
        string nombreNormalizado = nombreUsuario.Trim();
        if (nombreNormalizado.Length is < 2 or > 50)
        {
            return Result.Fallo("PERFIL_NOMBRE_INVALIDO", "El nombre debe tener entre 2 y 50 caracteres.");
        }

        Usuario? usuario = await _perfilRepository.GetByIdAsync(usuarioId, cancellationToken);
        if (usuario is null)
        {
            return Result.Fallo("PERFIL_NO_ENCONTRADO", "No se encontró el perfil solicitado.");
        }

        string? fotoAnterior = usuario.FotoPerfilUrl;
        if (fotoContenido is not null)
        {
            if (fotoNombreArchivo is null || fotoContentType is null)
            {
                return Result.Fallo("PERFIL_FOTO_INVALIDA", "La foto seleccionada no es válida.");
            }

            string? nuevaFoto = await _almacenamientoArchivos.GuardarImagenPerfilAsync(
                usuarioId,
                fotoNombreArchivo,
                fotoContentType,
                fotoContenido,
                cancellationToken);
            if (nuevaFoto is null)
            {
                return Result.Fallo("PERFIL_FOTO_INVALIDA", "La foto debe ser JPG, PNG o WebP y pesar como máximo 2 MB.");
            }

            usuario.FotoPerfilUrl = nuevaFoto;
        }

        usuario.NombreUsuarioVisible = nombreNormalizado;
        await _perfilRepository.UpdateAsync(usuario, cancellationToken);

        if (fotoContenido is not null && !string.IsNullOrWhiteSpace(fotoAnterior))
        {
            await _almacenamientoArchivos.EliminarAsync(fotoAnterior, cancellationToken);
        }

        return Result.Exito();
    }
}
