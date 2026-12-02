namespace HelpDeskIA.Negocio.Common;

public sealed class Resultado<T>
{
    private Resultado(bool esExito, T? valor, string? error, string? mensaje)
    {
        EsExito = esExito;
        Valor = valor;
        Error = error;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public T? Valor { get; }

    public string? Error { get; }

    public string? Mensaje { get; }

    public static Resultado<T> Exito(T valor) => new(true, valor, null, null);

    public static Resultado<T> Fallo(string error, string mensaje) => new(false, default, error, mensaje);
}
