namespace HelpDeskIA.ViewModels.Tickets;

public sealed class ListaTicketsViewModel
{
    public IReadOnlyList<TicketItemViewModel> Tickets { get; init; } = [];

    public int NumeroPagina { get; init; }

    public int TotalPaginas { get; init; }

    public int TotalElementos { get; init; }
}
