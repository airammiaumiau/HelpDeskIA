namespace HelpDeskIA.Entidades;

public sealed class UsuarioPermiso
{
    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public int PermisoId { get; set; }

    public Permiso Permiso { get; set; } = null!;
}
