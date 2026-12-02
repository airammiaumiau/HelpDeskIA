using HelpDeskIA.Entidades;
using HelpDeskIA.Negocio.Common;
using HelpDeskIA.Negocio.Interfaces.Repositories;
using HelpDeskIA.Negocio.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskIA.Datos.Repositories;

public sealed class UsuarioRepository(
    UserManager<Usuario> userManager,
    SignInManager<Usuario> signInManager,
    ICorreoSender correoSender) : IUsuarioRepository
{
    private readonly UserManager<Usuario> _userManager = userManager;
    private readonly SignInManager<Usuario> _signInManager = signInManager;
    private readonly ICorreoSender _correoSender = correoSender;

    public async Task<Result> LoginAsync(
        string correoElectronico,
        string contrasena,
        bool mantenerSesionIniciada,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Microsoft.AspNetCore.Identity.SignInResult resultado =
            await _signInManager.PasswordSignInAsync(
                correoElectronico,
                contrasena,
                mantenerSesionIniciada,
                lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            return Result.Exito();
        }

        return Result.Fallo(
            CodigosError.CredencialesInvalidas,
            "El correo electrónico o la contraseña no son válidos.");
    }

    public async Task<Result> RegisterSolicitanteAsync(
        string correoElectronico,
        string contrasena,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Usuario? usuarioExistente = await _userManager.FindByEmailAsync(correoElectronico);
        if (usuarioExistente is not null)
        {
            return Result.Fallo(
                CodigosError.CorreoDuplicado,
                "Ya existe una cuenta con ese correo electrónico.");
        }

        Usuario usuario = new()
        {
            UserName = correoElectronico,
            Email = correoElectronico,
            NombreUsuarioVisible = correoElectronico.Split('@')[0],
            UrlId = Ulid.NewUlid(),
            FechaCreacion = DateTime.UtcNow
        };

        IdentityResult resultado = await _userManager.CreateAsync(usuario, contrasena);
        if (!resultado.Succeeded)
        {
            string mensaje = resultado.Errors.FirstOrDefault()?.Description
                ?? "No fue posible crear la cuenta.";
            return Result.Fallo(CodigosError.RegistroFallido, mensaje);
        }

        IdentityResult resultadoRol = await _userManager.AddToRoleAsync(usuario, "Solicitante");
        if (!resultadoRol.Succeeded)
        {
            return Result.Fallo(
                CodigosError.RegistroFallido,
                "No fue posible asignar el rol al usuario.");
        }

        await _signInManager.SignInAsync(usuario, isPersistent: false);
        await _correoSender.SendBienvenidaAsync(
            usuario.Email,
            usuario.NombreUsuarioVisible,
            cancellationToken);
        return Result.Exito();
    }
}
