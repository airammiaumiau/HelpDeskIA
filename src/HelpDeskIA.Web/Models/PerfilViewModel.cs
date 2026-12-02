using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA.Models;

public sealed class PerfilViewModel
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Display(Name = "Correo electrónico")]
    public string CorreoElectronico { get; set; } = string.Empty;

    public string? FotoPerfilUrl { get; set; }

    [Display(Name = "Foto de perfil")]
    public IFormFile? Foto { get; set; }
}
