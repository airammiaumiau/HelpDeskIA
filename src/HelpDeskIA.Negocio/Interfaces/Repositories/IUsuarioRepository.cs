using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Result> LoginAsync(
        string correoElectronico,
        string contrasena,
        bool mantenerSesionIniciada,
        CancellationToken cancellationToken = default);

    Task<Result> RegisterSolicitanteAsync(
        string correoElectronico,
        string contrasena,
        CancellationToken cancellationToken = default);
}
