using System.Security.Claims;
using HelpDeskIA.Entidades;
using HelpDeskIA.Models;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Controllers;

[Authorize]
[Route("Perfil")]
public sealed class PerfilController(
    IPerfilService perfilService,
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager) : Controller
{
    private readonly IPerfilService _perfilService = perfilService;
    private readonly UserManager<Usuario> _userManager = userManager;
    private readonly SignInManager<Usuario> _signInManager = signInManager;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!TryGetUsuarioId(out int usuarioId))
        {
            return Forbid();
        }

        PerfilInfo? perfil = await _perfilService.GetByUsuarioIdAsync(usuarioId, HttpContext.RequestAborted);
        if (perfil is null)
        {
            return NotFound();
        }

        return View(new PerfilViewModel
        {
            NombreUsuario = perfil.NombreUsuario,
            CorreoElectronico = perfil.CorreoElectronico,
            FotoPerfilUrl = perfil.FotoPerfilUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PerfilViewModel modelo)
    {
        if (!TryGetUsuarioId(out int usuarioId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await CargarDatosActualesAsync(modelo, usuarioId);
            return View(modelo);
        }

        byte[]? fotoContenido = null;
        if (modelo.Foto is not null)
        {
            await using Stream stream = modelo.Foto.OpenReadStream();
            using MemoryStream buffer = new();
            await stream.CopyToAsync(buffer, HttpContext.RequestAborted);
            fotoContenido = buffer.ToArray();
        }

        Result resultado = await _perfilService.UpdateAsync(
            usuarioId,
            modelo.NombreUsuario,
            modelo.Foto?.FileName,
            modelo.Foto?.ContentType,
            fotoContenido,
            HttpContext.RequestAborted);
        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible actualizar el perfil.");
            await CargarDatosActualesAsync(modelo, usuarioId);
            return View(modelo);
        }

        Usuario? usuario = await _userManager.FindByIdAsync(usuarioId.ToString());
        if (usuario is not null)
        {
            await _signInManager.RefreshSignInAsync(usuario);
        }

        TempData["PerfilActualizado"] = "Tu perfil fue actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private bool TryGetUsuarioId(out int usuarioId)
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out usuarioId);
    }

    private async Task CargarDatosActualesAsync(PerfilViewModel modelo, int usuarioId)
    {
        PerfilInfo? perfil = await _perfilService.GetByUsuarioIdAsync(usuarioId, HttpContext.RequestAborted);
        if (perfil is null)
        {
            return;
        }

        modelo.CorreoElectronico = perfil.CorreoElectronico;
        modelo.FotoPerfilUrl = perfil.FotoPerfilUrl;
    }

}
