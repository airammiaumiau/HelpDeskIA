using System.Linq.Expressions;
using HelpDeskIA.Entidades;
using HelpDeskIA.Entidades.Common;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Context;

public sealed class HelpDeskIADbContext(DbContextOptions<HelpDeskIADbContext> opciones)
    : IdentityDbContext<Usuario, Rol, int>(opciones), IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    public DbSet<Permiso> Permisos => Set<Permiso>();

    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();

    public DbSet<UsuarioPermiso> UsuarioPermisos => Set<UsuarioPermiso>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
            .Property(usuario => usuario.UrlId)
            .HasConversion(
                urlId => urlId.ToString(),
                valor => Ulid.Parse(valor, null))
            .HasColumnType("char(26)")
            .HasMaxLength(26);
        modelBuilder.Entity<Usuario>()
            .HasIndex(usuario => usuario.UrlId)
            .IsUnique();
        modelBuilder.Entity<Usuario>()
            .Property(usuario => usuario.NombreUsuarioVisible)
            .HasMaxLength(50);
        modelBuilder.Entity<Usuario>()
            .Property(usuario => usuario.FotoPerfilUrl)
            .HasMaxLength(500);
        modelBuilder.Entity<Usuario>()
            .HasQueryFilter(usuario => !usuario.EstaEliminado);

        modelBuilder.Entity<Rol>()
            .Property(rol => rol.UrlId)
            .HasConversion(
                urlId => urlId.ToString(),
                valor => Ulid.Parse(valor, null))
            .HasColumnType("char(26)")
            .HasMaxLength(26);
        modelBuilder.Entity<Rol>()
            .HasIndex(rol => rol.UrlId)
            .IsUnique();

        modelBuilder.Entity<Permiso>()
            .Property(permiso => permiso.UrlId)
            .HasConversion(
                urlId => urlId.ToString(),
                valor => Ulid.Parse(valor, null))
            .HasColumnType("char(26)")
            .HasMaxLength(26);
        modelBuilder.Entity<Permiso>()
            .HasIndex(permiso => permiso.UrlId)
            .IsUnique();
        modelBuilder.Entity<Permiso>()
            .HasIndex(permiso => permiso.Nombre)
            .IsUnique();

        modelBuilder.Entity<RolPermiso>()
            .HasKey(relacion => new { relacion.RolId, relacion.PermisoId });
        modelBuilder.Entity<RolPermiso>()
            .HasQueryFilter(relacion => !relacion.Permiso.EstaEliminado);
        modelBuilder.Entity<UsuarioPermiso>()
            .HasKey(relacion => new { relacion.UsuarioId, relacion.PermisoId });
        modelBuilder.Entity<UsuarioPermiso>()
            .HasQueryFilter(relacion => !relacion.Permiso.EstaEliminado);

        modelBuilder.Entity<Ticket>()
            .Property(ticket => ticket.UrlId)
            .HasConversion(urlId => urlId.ToString(), valor => Ulid.Parse(valor, null))
            .HasColumnType("char(26)")
            .HasMaxLength(26);
        modelBuilder.Entity<Ticket>()
            .HasIndex(ticket => ticket.UrlId)
            .IsUnique();
        modelBuilder.Entity<Ticket>()
            .Property(ticket => ticket.Titulo)
            .HasMaxLength(200);
        modelBuilder.Entity<Ticket>()
            .Property(ticket => ticket.Descripcion)
            .HasMaxLength(4000);
        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.Usuario)
            .WithMany()
            .HasForeignKey(ticket => ticket.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Ticket>()
            .HasOne(ticket => ticket.AdministradorAsignado)
            .WithMany()
            .HasForeignKey(ticket => ticket.AdministradorAsignadoId)
            .OnDelete(DeleteBehavior.Restrict);

        foreach (Microsoft.EntityFrameworkCore.Metadata.IMutableEntityType tipoEntidad in
            modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(EntidadAuditable).IsAssignableFrom(tipoEntidad.ClrType))
            {
                modelBuilder.Entity(tipoEntidad.ClrType)
                    .HasQueryFilter(CreateGlobalFilter(tipoEntidad.ClrType));
            }
        }
    }

    private static LambdaExpression CreateGlobalFilter(Type tipoEntidad)
    {
        ParameterExpression parametro = Expression.Parameter(tipoEntidad, "entidad");
        MemberExpression propiedadEliminada = Expression.Property(
            parametro,
            nameof(EntidadAuditable.EstaEliminado));
        BinaryExpression noEliminada = Expression.Equal(
            propiedadEliminada,
            Expression.Constant(false));

        return Expression.Lambda(noEliminada, parametro);
    }
}
