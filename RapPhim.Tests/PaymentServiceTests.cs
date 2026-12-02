using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    [Collection("Sequential")]
    public sealed class PaymentServiceTests : IDisposable
    {
        private const int RoomId = 99;
        private readonly ILichChieuRepository _previousShowtimeRepository;
        private readonly IDanhMucProvider _previousCatalogProvider;
        private readonly IVeDaBanProvider _previousSoldTicketCounter;
        private readonly ITicketSalesRepository _previousTicketSalesRepository;
        private readonly Func<DateTime> _previousClock;
        private readonly InMemoryLichChieuRepository _showtimeRepository = new();
        private readonly FakeTicketSalesRepository _ticketSalesRepository = new(75000m);
        private readonly List<Ghe> _selectedSeats = new()
        {
            new() { MaGhe = 1, MaPhong = RoomId, TenGhe = "A1", LoaiGhe = "Th\u01b0\u1eddng", GiaPhuThu = 0, TrangThai = "Tr\u1ed1ng" },
            new() { MaGhe = 2, MaPhong = RoomId, TenGhe = "A2", LoaiGhe = "VIP", GiaPhuThu = 20000, TrangThai = "Tr\u1ed1ng" },
            new() { MaGhe = 3, MaPhong = RoomId, TenGhe = "A3", LoaiGhe = "\u0110\u00f4i", GiaPhuThu = 40000, TrangThai = "Tr\u1ed1ng" }
        };
        private readonly LichChieu _showtime;

        public PaymentServiceTests()
        {
            _previousShowtimeRepository = DataManager.Repository;
            _previousCatalogProvider = DataManager.DanhMucProvider;
            _previousSoldTicketCounter = DataManager.VeDaBanProvider;
            _previousTicketSalesRepository = DataManager.TicketSalesRepository;
            _previousClock = LichChieuService.Now;

            DataManager.DungRepository(_showtimeRepository, choPhepTaoMau: false);
            DataManager.DungDanhMucProvider(new FakeDanhMucProvider(
                new List<Phim>(),
                new List<PhongChieu> { new() { MaPhong = RoomId, TenPhong = "Test Room", SoGhe = 100 } }));
            DataManager.DungVeDaBanProvider(new BoDemVeDaBanProvider());
            DataManager.UseTicketSalesRepository(_ticketSalesRepository);
            LichChieuService.Now = () => DateTime.Now;

            _showtime = _showtimeRepository.Insert(new LichChieu
            {
                MaPhim = 1,
                MaPhong = RoomId,
                GioBatDau = DateTime.Now.AddDays(1),
                GioKetThuc = DateTime.Now.AddDays(1).AddHours(2),
                TenPhim = "Test Movie",
                TenPhong = "Test Room",
                ThoiLuongPhim = 120
            });
        }

        public void Dispose()
        {
            LichChieuService.Now = _previousClock;
            DataManager.DungDanhMucProvider(_previousCatalogProvider);
            DataManager.DungVeDaBanProvider(_previousSoldTicketCounter);
            DataManager.UseTicketSalesRepository(_previousTicketSalesRepository);
            DataManager.DungRepository(_previousShowtimeRepository);
        }

        [Fact]
        public void ProcessPayment_CalculatesRegularVipAndCoupleTicketPrices()
        {
            var result = PaymentService.ProcessPayment(_showtime.MaLichChieu, 1, _selectedSeats, "Cash");

            Assert.True(result.Succeeded, result.Message);
            Assert.NotNull(result.Transaction);
            Assert.Equal(285000m, result.Transaction.Invoice.TongTien);
            Assert.Equal(new[] { 75000m, 95000m, 115000m }, result.Transaction.Tickets.Select(ticket => ticket.GiaVe));
        }

        [Fact]
        public void ProcessPayment_RejectsSoldSeatsAndLocksShowtime()
        {
            var firstSale = PaymentService.ProcessPayment(_showtime.MaLichChieu, 1, _selectedSeats, "Cash");
            Assert.True(firstSale.Succeeded, firstSale.Message);

            int soldCount = DataManager.VeDaBanProvider.DemVeDaBan(_showtime.MaLichChieu);
            Assert.Equal(3, soldCount);
            Assert.False(LichChieuService.CoTheSuaXoa(_showtime, DateTime.Now, soldCount, out _));

            var duplicateSale = PaymentService.ProcessPayment(_showtime.MaLichChieu, 1, _selectedSeats, "Cash");
            Assert.False(duplicateSale.Succeeded);
            Assert.Contains("already been sold", duplicateSale.Message, StringComparison.Ordinal);
            Assert.Equal(3, DataManager.VeDaBanProvider.DemVeDaBan(_showtime.MaLichChieu));
        }

        [Fact]
        public void PaymentAndInvoiceForms_ConstructOnStaThread()
        {
            var result = PaymentService.ProcessPayment(_showtime.MaLichChieu, 1, _selectedSeats, "Card");
            Assert.True(result.Succeeded, result.Message);

            RunSta(() =>
            {
                using var paymentForm = new PaymentForm(_showtime.MaLichChieu, _selectedSeats, 1);
                using var invoiceForm = new InvoiceForm(result.Transaction!, _showtime, _selectedSeats);
            });
        }

        private static void RunSta(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception exception) { failure = exception; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null) throw new Exception("Form smoke test failed.", failure);
        }

        private sealed class FakeTicketSalesRepository : ITicketSalesRepository
        {
            private readonly decimal _basePrice;
            private readonly List<Ve> _soldTickets = new();
            private int _nextInvoiceId = 1;
            private int _nextTicketId = 1;

            public FakeTicketSalesRepository(decimal basePrice) => _basePrice = basePrice;

            public bool UpdatesSoldTicketCountTransactionally => false;

            public decimal GetBaseTicketPrice(int showtimeId) => _basePrice;

            public IReadOnlyList<Ve> GetSoldTickets(int showtimeId) => _soldTickets
                .Where(ticket => ticket.MaLichChieu == showtimeId)
                .ToList();

            public TicketSaleInvoice CreateInvoice(HoaDon invoice, IReadOnlyList<Ve> tickets)
            {
                invoice.MaHoaDon = _nextInvoiceId++;
                var savedTickets = tickets.Select(source => new Ve
                {
                    MaVe = _nextTicketId++,
                    MaHoaDon = invoice.MaHoaDon,
                    MaLichChieu = source.MaLichChieu,
                    MaGhe = source.MaGhe,
                    GiaVe = source.GiaVe,
                    NgayBan = invoice.NgayLap,
                    TrangThai = source.TrangThai
                }).ToList();
                _soldTickets.AddRange(savedTickets);
                return new TicketSaleInvoice { Invoice = invoice, Tickets = savedTickets };
            }
        }
    }
}
