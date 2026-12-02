using HelpDeskIA.Entidades.Enums;

namespace HelpDeskIA.Negocio.Common;

public sealed record TicketInfo(
    Ulid UrlId,
    string Titulo,
    string Descripcion,
    DateTime FechaCreacion,
    PrioridadTicket Prioridad,
    DateTime? FechaLimite,
    string CorreoSolicitante,
    Ulid? AdministradorAsignadoUrlId,
    string? CorreoAdministradorAsignado);
