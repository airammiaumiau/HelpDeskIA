using HelpDeskIA.Datos.Context;
using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Repositories;

public sealed class PerfilRepository(HelpDeskIADbContext context) : IPerfilRepository
{
    private readonly HelpDeskIADbContext _context = context;

    public Task<Usuario?> GetByIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        return _context.Users.SingleOrDefaultAsync(usuario => usuario.Id == usuarioId, cancellationToken);
    }

    public async Task UpdateAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
