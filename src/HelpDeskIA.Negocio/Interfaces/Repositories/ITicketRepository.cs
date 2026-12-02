using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<Pagina<Ticket>> GetByUsuarioIdAsync(int usuarioId, int pagina, int tamanoPagina, CancellationToken cancellationToken = default);

    Task<Pagina<Ticket>> GetAllAsync(int pagina, int tamanoPagina, CancellationToken cancellationToken = default);

    Task<Ticket?> GetByUrlIdAsync(Ulid urlId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdministradorInfo>> GetAdministradoresAsync(CancellationToken cancellationToken = default);

    Task<int?> GetUsuarioIdAdministradorAsync(Ulid administradorUrlId, CancellationToken cancellationToken = default);

    Task CreateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    void Delete(Ticket ticket);
}
