using RapPhim.Models;

namespace RapPhim.Data
{
    public interface ITicketSalesRepository
    {
        bool UpdatesSoldTicketCountTransactionally { get; }
        decimal GetBaseTicketPrice(int showtimeId);
        IReadOnlyList<Ve> GetSoldTickets(int showtimeId);
        TicketSaleInvoice CreateInvoice(HoaDon invoice, IReadOnlyList<Ve> tickets);
    }
}
