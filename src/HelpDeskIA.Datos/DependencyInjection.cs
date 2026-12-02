using HelpDeskIA.Datos.Context;
using HelpDeskIA.Datos.Interceptors;
using HelpDeskIA.Datos.Repositories;
using HelpDeskIA.Datos.Seed;
using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskIA.Datos;

public static class DependencyInjection
{
    public static IServiceCollection AddDatos(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        ArgumentNullException.ThrowIfNull(servicios);
        ArgumentNullException.ThrowIfNull(configuracion);

        string? cadenaConexion = configuracion.GetConnectionString("HelpDeskIA");
        if (string.IsNullOrWhiteSpace(cadenaConexion))
        {
            throw new InvalidOperationException(
                "La cadena de conexión 'ConnectionStrings:HelpDeskIA' no está configurada.");
        }

        servicios.AddSingleton<AuditoriaInterceptor>();
        servicios.AddScoped<IUsuarioRepository, UsuarioRepository>();
        servicios.AddScoped<IPerfilRepository, PerfilRepository>();
        servicios.AddScoped<ITicketRepository, TicketRepository>();
        servicios.AddScoped<IdentidadSeeder>();
        servicios.AddDbContext<HelpDeskIADbContext>((servicioProvider, opciones) =>
        {
            opciones.UseSqlServer(cadenaConexion, sqlServer =>
                sqlServer.UseCompatibilityLevel(160));
            opciones.AddInterceptors(
                servicioProvider.GetRequiredService<AuditoriaInterceptor>());
        });

        servicios.AddIdentity<Usuario, Rol>(opciones =>
        {
            opciones.User.RequireUniqueEmail = true;
            opciones.SignIn.RequireConfirmedEmail = false;
            opciones.Password.RequiredLength = 8;
        })
            .AddEntityFrameworkStores<HelpDeskIADbContext>()
            .AddDefaultTokenProviders();

        servicios.Configure<SecurityStampValidatorOptions>(opciones =>
        {
            double minutos = configuracion.GetValue<double?>("Identity:SecurityStampValidationMinutes")
                ?? 5;
            opciones.ValidationInterval = TimeSpan.FromMinutes(minutos);
        });

        servicios.AddDataProtection()
            .SetApplicationName("HelpDeskIA")
            .PersistKeysToDbContext<HelpDeskIADbContext>();

        return servicios;
    }
}
