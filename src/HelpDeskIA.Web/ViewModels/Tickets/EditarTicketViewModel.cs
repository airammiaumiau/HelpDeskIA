using System.ComponentModel.DataAnnotations;
using HelpDeskIA.Entidades.Enums;

namespace HelpDeskIA.ViewModels.Tickets;

public sealed class EditarTicketViewModel
{
    public Ulid UrlId { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de creación es obligatoria.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha de creación")]
    public DateTime FechaCreacion { get; set; }

    [Required(ErrorMessage = "Selecciona una prioridad.")]
    [Display(Name = "Prioridad")]
    public PrioridadTicket Prioridad { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha límite")]
    public DateTime? FechaLimite { get; set; }

    [Display(Name = "Administrador asignado")]
    public string? AdministradorAsignadoUrlId { get; set; }

    public IReadOnlyList<AdministradorOpcionViewModel> Administradores { get; set; } = [];
}

public sealed record AdministradorOpcionViewModel(string UrlId, string CorreoElectronico);
