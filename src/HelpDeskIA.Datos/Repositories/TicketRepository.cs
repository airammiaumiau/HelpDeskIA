using HelpDeskIA.Datos.Context;
using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskIA.Datos.Repositories;

public sealed class TicketRepository(HelpDeskIADbContext context) : ITicketRepository
{
    private readonly HelpDeskIADbContext _context = context;

    public async Task<Pagina<Ticket>> GetByUsuarioIdAsync(int usuarioId, int pagina, int tamanoPagina, CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = _context.Tickets
            .AsNoTracking()
            .Where(ticket => ticket.UsuarioId == usuarioId);
        int total = await consulta.CountAsync(cancellationToken);
        IReadOnlyList<Ticket> tickets = await consulta
            .Include(ticket => ticket.Usuario)
            .Include(ticket => ticket.AdministradorAsignado)
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);
        return new Pagina<Ticket>(tickets, pagina, tamanoPagina, total);
    }

    public async Task<Pagina<Ticket>> GetAllAsync(int pagina, int tamanoPagina, CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> consulta = _context.Tickets.AsNoTracking();
        int total = await consulta.CountAsync(cancellationToken);
        IReadOnlyList<Ticket> tickets = await consulta
            .Include(ticket => ticket.Usuario)
            .Include(ticket => ticket.AdministradorAsignado)
            .OrderByDescending(ticket => ticket.FechaCreacion)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);
        return new Pagina<Ticket>(tickets, pagina, tamanoPagina, total);
    }

    public Task<Ticket?> GetByUrlIdAsync(Ulid urlId, CancellationToken cancellationToken = default)
    {
        return _context.Tickets
            .Include(ticket => ticket.Usuario)
            .Include(ticket => ticket.AdministradorAsignado)
            .SingleOrDefaultAsync(ticket => ticket.UrlId == urlId, cancellationToken);
    }

    public async Task<IReadOnlyList<AdministradorInfo>> GetAdministradoresAsync(CancellationToken cancellationToken = default)
    {
        return await (
            from usuario in _context.Users.AsNoTracking()
            join usuarioRol in _context.UserRoles on usuario.Id equals usuarioRol.UserId
            join rol in _context.Roles on usuarioRol.RoleId equals rol.Id
            where rol.NormalizedName == "ADMINISTRADOR" && !usuario.EstaEliminado
            orderby usuario.Email
            select new AdministradorInfo(usuario.UrlId, usuario.Email ?? string.Empty))
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public Task<int?> GetUsuarioIdAdministradorAsync(Ulid administradorUrlId, CancellationToken cancellationToken = default)
    {
        return _context.Users
            .Where(usuario => usuario.UrlId == administradorUrlId && !usuario.EstaEliminado)
            .Select(usuario => (int?)usuario.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Delete(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
    }
}
