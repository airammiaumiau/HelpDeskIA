using HelpDeskIA.Entidades;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface IPerfilRepository
{
    Task<Usuario?> GetByIdAsync(int usuarioId, CancellationToken cancellationToken = default);

    Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken = default);
}
