using System.Security.Claims;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Services;
using HelpDeskIA.ViewModels.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Controllers;

[Authorize(Roles = "Solicitante,Administrador")]
[Route("Tickets")]
public sealed class TicketsController(ITicketService ticketService) : Controller
{
    private readonly ITicketService _ticketService = ticketService;

    [HttpGet]
    public async Task<IActionResult> Index(int pagina = 1)
    {
        if (!TryGetUsuarioId(out int usuarioId))
        {
            return Forbid();
        }

        Pagina<TicketInfo> paginaTickets = await _ticketService.GetTicketsUsuarioAsync(
            usuarioId,
            pagina,
            HttpContext.RequestAborted);
        return View(new ListaTicketsViewModel
        {
            Tickets = paginaTickets.Elementos.Select(ToViewModel).ToArray(),
            NumeroPagina = paginaTickets.NumeroPagina,
            TotalPaginas = paginaTickets.TotalPaginas,
            TotalElementos = paginaTickets.TotalElementos
        });
    }

    [HttpGet("Crear")]
    public IActionResult Crear()
    {
        return View(new CrearTicketViewModel());
    }

    [HttpPost("Crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearTicketViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        if (!TryGetUsuarioId(out int usuarioId))
        {
            return Forbid();
        }

        Resultado<TicketInfo> resultado = await _ticketService.CreateTicketAsync(
            usuarioId,
            modelo.Titulo,
            modelo.Descripcion,
            HttpContext.RequestAborted);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible crear el ticket.");
            return View(modelo);
        }

        return User.IsInRole("Administrador")
            ? RedirectToAction("Index", "MyTicket")
            : RedirectToAction(nameof(Index));
    }

    [HttpGet("Detalle/{urlId}")]
    public async Task<IActionResult> Detalle(Ulid urlId)
    {
        if (!TryGetUsuarioId(out int usuarioId))
        {
            return Forbid();
        }

        Resultado<TicketInfo> resultado = await _ticketService.GetTicketUsuarioAsync(
            urlId,
            usuarioId,
            HttpContext.RequestAborted);
        return resultado.EsExito && resultado.Valor is not null
            ? View(ToViewModel(resultado.Valor))
            : NotFound();
    }

    private bool TryGetUsuarioId(out int usuarioId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out usuarioId);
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
