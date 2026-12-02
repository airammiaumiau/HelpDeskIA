using HelpDeskIA.Entidades.Common;

namespace HelpDeskIA.Entidades;

public sealed class Permiso : EntidadAuditable
{
    public int Id { get; set; }

    public Ulid UrlId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Modulo { get; set; } = string.Empty;
}
