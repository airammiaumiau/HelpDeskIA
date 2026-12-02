using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA.Entidades;

public sealed class Rol : IdentityRole<int>
{
    public Ulid UrlId { get; set; }
}
