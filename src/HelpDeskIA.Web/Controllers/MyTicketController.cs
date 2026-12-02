using HelpDeskIA.Entidades.Enums;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Controllers;

[Authorize(Roles = "Administrador")]
[Route("MyTicket")]
public sealed class MyTicketController(ITicketService ticketService) : Controller
{
    private readonly ITicketService _ticketService = ticketService;

    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1)
    {
        Pagina<TicketInfo> paginaTickets = await _ticketService.GetTicketsAdministracionAsync(
            pagina,
            HttpContext.RequestAborted);
        return View(new MyTicketViewModel
        {
            Tickets = paginaTickets.Elementos.Select(ToViewModel).ToArray(),
            NumeroPagina = paginaTickets.NumeroPagina,
            TotalPaginas = paginaTickets.TotalPaginas,
            TotalElementos = paginaTickets.TotalElementos
        });
    }

    [HttpGet("Editar/{urlId}")]
    public async Task<IActionResult> Editar(Ulid urlId)
    {
        Resultado<TicketInfo> ticket = await _ticketService.GetTicketAdministracionAsync(urlId, HttpContext.RequestAborted);
        if (!ticket.EsExito || ticket.Valor is null)
        {
            return NotFound();
        }

        return View(await CrearEditarViewModelAsync(ticket.Valor));
    }

    [HttpPost("Editar/{urlId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Ulid urlId, EditarTicketViewModel modelo)
    {
        if (urlId != modelo.UrlId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            modelo.Administradores = await ObtenerAdministradoresAsync();
            return View(modelo);
        }

        Ulid? administradorUrlId = null;
        if (!string.IsNullOrWhiteSpace(modelo.AdministradorAsignadoUrlId))
        {
            if (!Ulid.TryParse(modelo.AdministradorAsignadoUrlId, out Ulid valor))
            {
                ModelState.AddModelError(nameof(modelo.AdministradorAsignadoUrlId), "El administrador seleccionado no es válido.");
                modelo.Administradores = await ObtenerAdministradoresAsync();
                return View(modelo);
            }

            administradorUrlId = valor;
        }

        Resultado<TicketInfo> resultado = await _ticketService.UpdateAdministracionAsync(
            urlId,
            modelo.FechaCreacion,
            modelo.Prioridad,
            modelo.FechaLimite,
            administradorUrlId,
            HttpContext.RequestAborted);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible actualizar el ticket.");
            modelo.Administradores = await ObtenerAdministradoresAsync();
            return View(modelo);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Eliminar/{urlId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(Ulid urlId)
    {
        await _ticketService.DeleteAdministracionAsync(urlId, HttpContext.RequestAborted);
        return RedirectToAction(nameof(Index));
    }

    private async Task<EditarTicketViewModel> CrearEditarViewModelAsync(TicketInfo ticket)
    {
        return new EditarTicketViewModel
        {
            UrlId = ticket.UrlId,
            Titulo = ticket.Titulo,
            Descripcion = ticket.Descripcion,
            FechaCreacion = ticket.FechaCreacion,
            Prioridad = ticket.Prioridad,
            FechaLimite = ticket.FechaLimite,
            AdministradorAsignadoUrlId = ticket.AdministradorAsignadoUrlId?.ToString(),
            Administradores = await ObtenerAdministradoresAsync()
        };
    }

    private async Task<IReadOnlyList<AdministradorOpcionViewModel>> ObtenerAdministradoresAsync()
    {
        IReadOnlyList<AdministradorInfo> administradores = await _ticketService.GetAdministradoresAsync(HttpContext.RequestAborted);
        return administradores.Select(administrador =>
            new AdministradorOpcionViewModel(administrador.UrlId.ToString(), administrador.CorreoElectronico)).ToArray();
    }

    private static TicketItemViewModel ToViewModel(TicketInfo ticket)
    {
        return new TicketItemViewModel(
            ticket.UrlId,
            ticket.Titulo,
            ticket.Descripcion,
            ticket.FechaCreacion,
            ticket.Prioridad,
            ticket.FechaLimite,
            ticket.CorreoSolicitante,
            ticket.CorreoAdministradorAsignado);
    }
}
