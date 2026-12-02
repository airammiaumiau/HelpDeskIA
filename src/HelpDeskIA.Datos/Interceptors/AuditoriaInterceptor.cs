using HelpDeskIA.Entidades.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HelpDeskIA.Datos.Interceptors;

public sealed class AuditoriaInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> resultado)
    {
        ApplyAuditoria(eventData.Context);
        return resultado;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> resultado,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ApplyAuditoria(eventData.Context);
        return ValueTask.FromResult(resultado);
    }

    private static void ApplyAuditoria(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        DateTime ahora = DateTime.UtcNow;
        foreach (Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<EntidadAuditable> entrada in
            context.ChangeTracker.Entries<EntidadAuditable>())
        {
            if (entrada.State == EntityState.Deleted)
            {
                if (entrada.Entity.EstaEliminado)
                {
                    entrada.State = EntityState.Unchanged;
                    continue;
                }

                entrada.State = EntityState.Modified;
                entrada.Entity.EstaEliminado = true;
                entrada.Entity.FechaEliminacion = ahora;
                entrada.Entity.FechaModificacion = ahora;
            }
            else if (entrada.State == EntityState.Added)
            {
                entrada.Entity.FechaCreacion = ahora;
                entrada.Entity.ModificadoPorId = null;
                entrada.Entity.FechaModificacion = null;
            }
            else if (entrada.State == EntityState.Modified)
            {
                entrada.Entity.FechaModificacion = ahora;
            }
        }
    }
}
