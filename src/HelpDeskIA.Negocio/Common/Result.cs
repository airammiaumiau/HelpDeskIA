namespace HelpDeskIA.Negocio.Common;

public sealed class Result
{
    private Result(bool esExito, string? error, string? mensaje)
    {
        EsExito = esExito;
        Error = error;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public string? Error { get; }

    public string? Mensaje { get; }

    public static Result Exito() => new(true, null, null);

    public static Result Fallo(string error, string mensaje) => new(false, error, mensaje);
}
