namespace HelpDeskIA.Negocio.Common;

public sealed record Pagina<T>(
    IReadOnlyList<T> Elementos,
    int NumeroPagina,
    int TamanoPagina,
    int TotalElementos)
{
    public int TotalPaginas => (int)Math.Ceiling((double)TotalElementos / TamanoPagina);
}
