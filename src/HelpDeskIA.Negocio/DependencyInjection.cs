using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.Negocio.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDeskIA.Negocio;

public static class DependencyInjection
{
    public static IServiceCollection AddNegocio(this IServiceCollection servicios)
    {
        ArgumentNullException.ThrowIfNull(servicios);

        servicios.AddScoped<ICuentaService, CuentaService>();
        servicios.AddScoped<IPerfilService, PerfilService>();
        servicios.AddScoped<ITicketService, TicketService>();

        return servicios;
    }
}
