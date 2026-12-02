using HelpDeskIA.Entidades;
using HelpDeskIA.Entidades.Enums;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;

namespace HelpDeskIA.Negocio.Services;

public sealed class TicketService(ITicketRepository ticketRepository) : ITicketService
{
    private const int MaxTicketsPorPagina = 25;
    private readonly ITicketRepository _ticketRepository = ticketRepository;

    public async Task<Pagina<TicketInfo>> GetTicketsUsuarioAsync(int usuarioId, int pagina, CancellationToken cancellationToken = default)
    {
        pagina = Math.Max(1, pagina);
        Pagina<Ticket> tickets = await _ticketRepository.GetByUsuarioIdAsync(usuarioId, pagina, MaxTicketsPorPagina, cancellationToken);
        return CrearPagina(tickets);
    }

    public async Task<Pagina<TicketInfo>> GetTicketsAdministracionAsync(int pagina, CancellationToken cancellationToken = default)
    {
        pagina = Math.Max(1, pagina);
        Pagina<Ticket> tickets = await _ticketRepository.GetAllAsync(pagina, MaxTicketsPorPagina, cancellationToken);
        return CrearPagina(tickets);
    }

    public Task<IReadOnlyList<AdministradorInfo>> GetAdministradoresAsync(CancellationToken cancellationToken = default)
    {
        return _ticketRepository.GetAdministradoresAsync(cancellationToken);
    }

    public async Task<Resultado<TicketInfo>> GetTicketAdministracionAsync(Ulid urlId, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await _ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        return ticket is null
            ? Resultado<TicketInfo>.Fallo("TICKET_NO_ENCONTRADO", "No se encontró el ticket solicitado.")
            : Resultado<TicketInfo>.Exito(ToInfo(ticket));
    }

    public async Task<Resultado<TicketInfo>> GetTicketUsuarioAsync(Ulid urlId, int usuarioId, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await _ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null || ticket.UsuarioId != usuarioId)
        {
            return Resultado<TicketInfo>.Fallo("TICKET_NO_ENCONTRADO", "No se encontró el ticket solicitado.");
        }

        return Resultado<TicketInfo>.Exito(ToInfo(ticket));
    }

    public async Task<Resultado<TicketInfo>> CreateTicketAsync(
        int usuarioId,
        string titulo,
        string descripcion,
        CancellationToken cancellationToken = default)
    {
        string tituloNormalizado = titulo.Trim();
        string descripcionNormalizada = descripcion.Trim();
        if (tituloNormalizado.Length is 0 or > 200 || descripcionNormalizada.Length is 0 or > 4000)
        {
            return Resultado<TicketInfo>.Fallo("TICKET_DATOS_INVALIDOS", "Revisa el título y la descripción del ticket.");
        }

        Ticket ticket = new()
        {
            UrlId = Ulid.NewUlid(),
            Titulo = tituloNormalizado,
            Descripcion = descripcionNormalizada,
            Prioridad = PrioridadTicket.Media,
            UsuarioId = usuarioId
        };
        await _ticketRepository.CreateAsync(ticket, cancellationToken);
        Ticket? creado = await _ticketRepository.GetByUrlIdAsync(ticket.UrlId, cancellationToken);
        if (creado is null)
        {
            throw new InvalidOperationException("El ticket recién creado no se pudo volver a consultar.");
        }

        return Resultado<TicketInfo>.Exito(ToInfo(creado));
    }

    public async Task<Resultado<TicketInfo>> UpdateAdministracionAsync(
        Ulid urlId,
        DateTime fechaCreacion,
        PrioridadTicket prioridad,
        DateTime? fechaLimite,
        Ulid? administradorAsignadoUrlId,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(prioridad))
        {
            return Resultado<TicketInfo>.Fallo("TICKET_PRIORIDAD_INVALIDA", "La prioridad seleccionada no es válida.");
        }

        Ticket? ticket = await _ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null)
        {
            return Resultado<TicketInfo>.Fallo("TICKET_NO_ENCONTRADO", "No se encontró el ticket solicitado.");
        }

        IReadOnlyList<AdministradorInfo> administradores = await _ticketRepository.GetAdministradoresAsync(cancellationToken);
        AdministradorInfo? administrador = administradorAsignadoUrlId is null
            ? null
            : administradores.SingleOrDefault(item => item.UrlId == administradorAsignadoUrlId.Value);
        if (administradorAsignadoUrlId is not null && administrador is null)
        {
            return Resultado<TicketInfo>.Fallo("TICKET_ADMIN_INVALIDO", "El administrador seleccionado no es válido.");
        }

        int? administradorId = administrador is null
            ? null
            : await _ticketRepository.GetUsuarioIdAdministradorAsync(administrador.UrlId, cancellationToken);
        if (administrador is not null && administradorId is null)
        {
            return Resultado<TicketInfo>.Fallo("TICKET_ADMIN_INVALIDO", "El administrador seleccionado ya no está disponible.");
        }

        ticket.FechaCreacion = AsegurarUtc(fechaCreacion);
        ticket.Prioridad = prioridad;
        ticket.FechaLimite = fechaLimite is null ? null : AsegurarUtc(fechaLimite.Value);
        ticket.AdministradorAsignadoId = administradorId;
        await _ticketRepository.SaveChangesAsync(cancellationToken);
        Ticket? actualizado = await _ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (actualizado is null)
        {
            throw new InvalidOperationException("El ticket actualizado no se pudo volver a consultar.");
        }

        return Resultado<TicketInfo>.Exito(ToInfo(actualizado));
    }

    public async Task<Resultado<bool>> DeleteAdministracionAsync(Ulid urlId, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = await _ticketRepository.GetByUrlIdAsync(urlId, cancellationToken);
        if (ticket is null)
        {
            return Resultado<bool>.Exito(true);
        }

        _ticketRepository.Delete(ticket);
        await _ticketRepository.SaveChangesAsync(cancellationToken);
        return Resultado<bool>.Exito(true);
    }

    private static Pagina<TicketInfo> CrearPagina(Pagina<Ticket> pagina)
    {
        IReadOnlyList<TicketInfo> elementos = pagina.Elementos.Select(ToInfo).ToArray();
        return new Pagina<TicketInfo>(elementos, pagina.NumeroPagina, pagina.TamanoPagina, pagina.TotalElementos);
    }

    private static TicketInfo ToInfo(Ticket ticket)
    {
        return new TicketInfo(
            ticket.UrlId,
            ticket.Titulo,
            ticket.Descripcion,
            ticket.FechaCreacion,
            ticket.Prioridad,
            ticket.FechaLimite,
            ticket.Usuario.Email ?? string.Empty,
            ticket.AdministradorAsignado?.UrlId,
            ticket.AdministradorAsignado?.Email);
    }

    private static DateTime AsegurarUtc(DateTime valor)
    {
        return valor.Kind switch
        {
            DateTimeKind.Utc => valor,
            DateTimeKind.Local => valor.ToUniversalTime(),
            _ => DateTime.SpecifyKind(valor, DateTimeKind.Utc)
        };
    }
}
