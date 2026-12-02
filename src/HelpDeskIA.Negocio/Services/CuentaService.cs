using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Negocio.Services;

public sealed class CuentaService(IUsuarioRepository usuarioRepository) : ICuentaService
{
    private readonly IUsuarioRepository _usuarioRepository = usuarioRepository;

    public Task<Result> LoginAsync(
        string correoElectronico,
        string contrasena,
        bool mantenerSesionIniciada,
        CancellationToken cancellationToken = default)
    {
        return _usuarioRepository.LoginAsync(
            correoElectronico,
            contrasena,
            mantenerSesionIniciada,
            cancellationToken);
    }

    public Task<Result> RegisterSolicitanteAsync(
        string correoElectronico,
        string contrasena,
        CancellationToken cancellationToken = default)
    {
        return _usuarioRepository.RegisterSolicitanteAsync(
            correoElectronico,
            contrasena,
            cancellationToken);
    }
}
