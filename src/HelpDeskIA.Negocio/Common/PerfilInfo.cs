namespace HelpDeskIA.Negocio.Common;

public sealed record PerfilInfo(
    string NombreUsuario,
    string CorreoElectronico,
    string? FotoPerfilUrl,
    DateTime FechaCreacion);
