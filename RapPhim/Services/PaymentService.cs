using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    public sealed record PaymentResult(bool Succeeded, string Message, TicketSaleInvoice? Transaction = null);

    public static class PaymentService
    {
        private static readonly string[] SupportedPaymentMethods = { "Cash", "Bank transfer", "Card" };

        public static IReadOnlyList<Ve> GetSoldTickets(int showtimeId) => DataManager.TicketSalesRepository.GetSoldTickets(showtimeId);

        public static decimal CalculateUnitPrice(int showtimeId, Ghe seat) =>
            DataManager.TicketSalesRepository.GetBaseTicketPrice(showtimeId) + seat.GiaPhuThu;

        public static PaymentResult ProcessPayment(
            int showtimeId,
            int staffId,
            IReadOnlyCollection<Ghe> selectedSeats,
            string paymentMethod)
        {
            if (selectedSeats == null || selectedSeats.Count == 0)
                return new(false, "Select at least one seat.");
            if (staffId <= 0)
                return new(false, "The staff ID is invalid.");
            if (!SupportedPaymentMethods.Contains(paymentMethod, StringComparer.Ordinal))
                return new(false, "The payment method is not supported.");
            if (selectedSeats.Any(seat => seat == null || seat.MaGhe <= 0)
                || selectedSeats.Select(seat => seat.MaGhe).Distinct().Count() != selectedSeats.Count)
                return new(false, "The selected seats are invalid or duplicated.");

            DataManager.TaiLai();
            var showtime = DataManager.DanhSachLichChieu.FirstOrDefault(item => item.MaLichChieu == showtimeId);
            if (showtime == null) return new(false, "Showtime not found.");
            if (showtime.GioBatDau <= DateTime.Now) return new(false, "The showtime has already started.");
            if (selectedSeats.Any(seat => seat.MaPhong != showtime.MaPhong || seat.TrangThai != "Tr\u1ed1ng"))
                return new(false, "A selected seat is unavailable or belongs to another room.");

            try
            {
                var soldSeatIds = GetSoldTickets(showtimeId).Select(ticket => ticket.MaGhe).ToHashSet();
                var soldSeat = selectedSeats.FirstOrDefault(seat => soldSeatIds.Contains(seat.MaGhe));
                if (soldSeat != null) return new(false, $"Seat {soldSeat.TenGhe} has already been sold.");
            }
            catch (Exception exception)
            {
                return new(false, "Unable to read seat availability: " + exception.Message);
            }

            var tickets = selectedSeats.Select(seat => new Ve
            {
                MaLichChieu = showtimeId,
                MaGhe = seat.MaGhe,
                GiaVe = CalculateUnitPrice(showtimeId, seat),
                TrangThai = "\u0110\u00e3 b\u00e1n"
            }).ToList();
            var invoice = new HoaDon
            {
                MaNhanVien = staffId,
                NgayLap = DateTime.Now,
                TongTien = tickets.Sum(ticket => ticket.GiaVe),
                PhuongThucTT = paymentMethod
            };

            bool soldCountUpdated = false;
            try
            {
                var repository = DataManager.TicketSalesRepository;
                if (!repository.UpdatesSoldTicketCountTransactionally)
                {
                    var result = LichChieuService.GhiNhanBanVe(showtimeId, tickets.Count);
                    if (!result.ThanhCong) return new(false, result.ThongBao);
                    soldCountUpdated = true;
                }

                var savedTransaction = repository.CreateInvoice(invoice, tickets);
                DataManager.TaiLai();
                return new(true, "Payment completed successfully.", savedTransaction);
            }
            catch (Exception exception)
            {
                if (soldCountUpdated) LichChieuService.HuyVe(showtimeId, tickets.Count);
                return new(false, "Payment failed: " + exception.Message);
            }
        }
    }
}
