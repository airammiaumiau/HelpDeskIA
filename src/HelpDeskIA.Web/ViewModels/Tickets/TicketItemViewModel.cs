using HelpDeskIA.Entidades.Enums;

namespace HelpDeskIA.ViewModels.Tickets;

public sealed record TicketItemViewModel(
    Ulid UrlId,
    string Titulo,
    string Descripcion,
    DateTime FechaCreacion,
    PrioridadTicket Prioridad,
    DateTime? FechaLimite,
    string CorreoSolicitante,
    string? CorreoAdministradorAsignado);
