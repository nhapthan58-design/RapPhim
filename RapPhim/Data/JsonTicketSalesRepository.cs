using System.Text.Json;
using RapPhim.Models;

namespace RapPhim.Data
{
    public sealed class JsonTicketSalesRepository : ITicketSalesRepository
    {
        public bool UpdatesSoldTicketCountTransactionally => false;

        private static readonly object Sync = new();
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private readonly string _filePath;

        public JsonTicketSalesRepository(string? filePath = null)
        {
            string baseDirectory = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
            _filePath = filePath ?? Path.Combine(baseDirectory, "banve.json");
        }

        public decimal GetBaseTicketPrice(int showtimeId) => 75000m;

        public IReadOnlyList<Ve> GetSoldTickets(int showtimeId)
        {
            lock (Sync)
            {
                return ReadAll().SelectMany(item => item.Tickets)
                    .Where(ticket => ticket.MaLichChieu == showtimeId && ticket.TrangThai == "\u0110\u00e3 b\u00e1n")
                    .Select(CloneTicket)
                    .ToList();
            }
        }

        public TicketSaleInvoice CreateInvoice(HoaDon invoice, IReadOnlyList<Ve> tickets)
        {
            if (tickets.Count == 0) throw new InvalidOperationException("Select at least one seat.");
            if (tickets.Select(ticket => ticket.MaGhe).Distinct().Count() != tickets.Count)
                throw new InvalidOperationException("The selected seats contain duplicate IDs.");

            lock (Sync)
            {
                var invoices = ReadAll();
                var soldSeatIds = invoices.SelectMany(item => item.Tickets)
                    .Where(ticket => ticket.MaLichChieu == tickets[0].MaLichChieu && ticket.TrangThai == "\u0110\u00e3 b\u00e1n")
                    .Select(ticket => ticket.MaGhe)
                    .ToHashSet();
                if (tickets.Any(ticket => soldSeatIds.Contains(ticket.MaGhe)))
                    throw new InvalidOperationException("One or more selected seats have already been sold.");

                int invoiceId = invoices.Select(item => item.Invoice.MaHoaDon).DefaultIfEmpty(0).Max() + 1;
                int ticketId = invoices.SelectMany(item => item.Tickets).Select(ticket => ticket.MaVe).DefaultIfEmpty(0).Max();
                invoice.MaHoaDon = invoiceId;
                var savedTickets = tickets.Select(source =>
                {
                    var ticket = CloneTicket(source);
                    ticket.MaVe = ++ticketId;
                    ticket.MaHoaDon = invoiceId;
                    ticket.NgayBan = invoice.NgayLap;
                    ticket.TrangThai = "\u0110\u00e3 b\u00e1n";
                    return ticket;
                }).ToList();

                var transaction = new TicketSaleInvoice { Invoice = invoice, Tickets = savedTickets };
                invoices.Add(transaction);
                WriteAll(invoices);
                return transaction;
            }
        }

        private List<TicketSaleInvoice> ReadAll()
        {
            if (!File.Exists(_filePath)) return new List<TicketSaleInvoice>();
            return JsonSerializer.Deserialize<List<TicketSaleInvoice>>(File.ReadAllText(_filePath), Options)
                ?? new List<TicketSaleInvoice>();
        }

        private void WriteAll(IEnumerable<TicketSaleInvoice> invoices)
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            string temporaryPath = _filePath + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(invoices, Options));
            File.Move(temporaryPath, _filePath, overwrite: true);
        }

        private static Ve CloneTicket(Ve source) => new()
        {
            MaVe = source.MaVe,
            MaHoaDon = source.MaHoaDon,
            MaLichChieu = source.MaLichChieu,
            MaGhe = source.MaGhe,
            GiaVe = source.GiaVe,
            NgayBan = source.NgayBan,
            TrangThai = source.TrangThai
        };
    }
}
