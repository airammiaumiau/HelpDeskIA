using HelpDeskIA.Entidades;
using HelpDeskIA.Models;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskIA.Controllers;

[Route("Cuenta")]
public sealed class CuentaController(
    ICuentaService cuentaService,
    SignInManager<Usuario> signInManager) : Controller
{
    private readonly ICuentaService _cuentaService = cuentaService;
    private readonly SignInManager<Usuario> _signInManager = signInManager;

    [HttpGet("Login")]
    public IActionResult Login()
    {
        return View("/Views/Cuenta/Login.cshtml", new LoginViewModel());
    }

    [HttpPost("Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View("/Views/Cuenta/Login.cshtml", modelo);
        }

        Result resultado = await _cuentaService.LoginAsync(
            modelo.CorreoElectronico,
            modelo.Contrasena,
            modelo.MantenerSesionIniciada,
            HttpContext.RequestAborted);

        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible iniciar sesión.");
            modelo.Contrasena = string.Empty;
            return View("/Views/Cuenta/Login.cshtml", modelo);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("CerrarSesion")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }

    [HttpGet("Registro")]
    public IActionResult Registro()
    {
        return View("/Views/Cuenta/Registro.cshtml", new RegistroViewModel());
    }

    [HttpPost("Registro")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View("/Views/Cuenta/Registro.cshtml", modelo);
        }

        Result resultado = await _cuentaService.RegisterSolicitanteAsync(
            modelo.CorreoElectronico,
            modelo.Contrasena,
            HttpContext.RequestAborted);

        if (!resultado.EsExito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible registrar la cuenta.");
            modelo.Contrasena = string.Empty;
            modelo.ConfirmarContrasena = string.Empty;
            return View("/Views/Cuenta/Registro.cshtml", modelo);
        }

        return RedirectToAction("Index", "Home");
    }
}
