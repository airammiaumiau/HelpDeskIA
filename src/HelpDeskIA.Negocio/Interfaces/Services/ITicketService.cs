using HelpDeskIA.Entidades.Enums;
using HelpDeskIA.Negocio.Common;

namespace HelpDeskIA.Negocio.Interfaces.Services;

public interface ITicketService
{
    Task<Pagina<TicketInfo>> GetTicketsUsuarioAsync(int usuarioId, int pagina, CancellationToken cancellationToken = default);

    Task<Pagina<TicketInfo>> GetTicketsAdministracionAsync(int pagina, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdministradorInfo>> GetAdministradoresAsync(CancellationToken cancellationToken = default);

    Task<Resultado<TicketInfo>> GetTicketAdministracionAsync(Ulid urlId, CancellationToken cancellationToken = default);

    Task<Resultado<TicketInfo>> GetTicketUsuarioAsync(Ulid urlId, int usuarioId, CancellationToken cancellationToken = default);

    Task<Resultado<TicketInfo>> CreateTicketAsync(
        int usuarioId,
        string titulo,
        string descripcion,
        CancellationToken cancellationToken = default);

    Task<Resultado<TicketInfo>> UpdateAdministracionAsync(
        Ulid urlId,
        DateTime fechaCreacion,
        PrioridadTicket prioridad,
        DateTime? fechaLimite,
        Ulid? administradorAsignadoUrlId,
        CancellationToken cancellationToken = default);

    Task<Resultado<bool>> DeleteAdministracionAsync(Ulid urlId, CancellationToken cancellationToken = default);
}
