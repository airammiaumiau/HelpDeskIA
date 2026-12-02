using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA.Entidades;

public sealed class Usuario : IdentityUser<int>
{
    public Ulid UrlId { get; set; }

    public string NombreUsuarioVisible { get; set; } = string.Empty;

    public string? FotoPerfilUrl { get; set; }

    public DateTime FechaCreacion { get; set; }

    public int? CreadoPorId { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? ModificadoPorId { get; set; }

    public bool EstaEliminado { get; set; }

    public DateTime? FechaEliminacion { get; set; }
}
