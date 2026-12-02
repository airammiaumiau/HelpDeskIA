using HelpDeskIA.Datos.Context;
using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Seed;

public sealed class IdentidadSeeder(
    HelpDeskIADbContext context,
    RoleManager<Rol> roleManager)
{
    private readonly HelpDeskIADbContext _context = context;
    private readonly RoleManager<Rol> _roleManager = roleManager;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedPermisosAsync(cancellationToken);
        await SeedAsignacionesAsync(cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        string[] nombresRoles = ["Solicitante", "Agente", "Administrador"];
        foreach (string nombreRol in nombresRoles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!await _roleManager.RoleExistsAsync(nombreRol))
            {
                Rol rol = new()
                {
                    Name = nombreRol,
                    NormalizedName = nombreRol.ToUpperInvariant(),
                    UrlId = Ulid.NewUlid()
                };
                await _roleManager.CreateAsync(rol);
            }
        }
    }

    private async Task SeedPermisosAsync(CancellationToken cancellationToken)
    {
        (string Nombre, string Descripcion, string Modulo)[] permisos =
        [
            (Permisos.Cuenta.Registro, "Registrar una cuenta", "Cuenta"),
            (Permisos.Cuenta.Login, "Iniciar sesión", "Cuenta"),
            (Permisos.Cuenta.RecuperarContrasena, "Recuperar contraseña", "Cuenta"),
            (Permisos.Usuarios.Administrar, "Administrar usuarios", "Usuarios")
        ];

        foreach ((string nombre, string descripcion, string modulo) in permisos)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Permiso? permiso = await _context.Permisos
                .SingleOrDefaultAsync(item => item.Nombre == nombre, cancellationToken);

            if (permiso is null)
            {
                _context.Permisos.Add(new Permiso
                {
                    UrlId = Ulid.NewUlid(),
                    Nombre = nombre,
                    Descripcion = descripcion,
                    Modulo = modulo,
                    FechaCreacion = DateTime.UtcNow
                });
            }
            else
            {
                permiso.Descripcion = descripcion;
                permiso.Modulo = modulo;
            }
        }
    }

    private async Task SeedAsignacionesAsync(CancellationToken cancellationToken)
    {
        Rol? administrador = await _roleManager.FindByNameAsync("Administrador");
        if (administrador is null)
        {
            return;
        }

        List<Permiso> permisos = await _context.Permisos.ToListAsync(cancellationToken);
        foreach (Permiso permiso in permisos)
        {
            bool existe = await _context.RolPermisos.AnyAsync(
                relacion => relacion.RolId == administrador.Id
                    && relacion.PermisoId == permiso.Id,
                cancellationToken);
            if (!existe)
            {
                _context.RolPermisos.Add(new RolPermiso
                {
                    RolId = administrador.Id,
                    PermisoId = permiso.Id
                });
            }
        }
    }
}
