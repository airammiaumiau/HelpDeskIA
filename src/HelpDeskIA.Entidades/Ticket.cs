using HelpDeskIA.Entidades.Common;
using HelpDeskIA.Entidades.Enums;

namespace HelpDeskIA.Entidades;

public sealed class Ticket : EntidadAuditable
{
    public int Id { get; set; }

    public Ulid UrlId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public PrioridadTicket Prioridad { get; set; } = PrioridadTicket.Media;

    public DateTime? FechaLimite { get; set; }

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public int? AdministradorAsignadoId { get; set; }

    public Usuario? AdministradorAsignado { get; set; }
}
