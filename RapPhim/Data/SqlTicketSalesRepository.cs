using System.Data;
using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    public sealed class SqlTicketSalesRepository : ITicketSalesRepository
    {
        public bool UpdatesSoldTicketCountTransactionally => true;

        private readonly string _connectionString;

        public SqlTicketSalesRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("A connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public decimal GetBaseTicketPrice(int showtimeId)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand("SELECT GiaVeGoc FROM LichChieu WHERE MaLichChieu = @id;", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
            object? value = command.ExecuteScalar();
            if (value == null || value == DBNull.Value) throw new InvalidOperationException("Showtime not found.");
            return Convert.ToDecimal(value);
        }

        public IReadOnlyList<Ve> GetSoldTickets(int showtimeId)
        {
            const string sql = "SELECT MaVe, MaHoaDon, MaLichChieu, MaGhe, GiaVe, NgayBan, TrangThai FROM Ve WHERE MaLichChieu = @id AND TrangThai = N'\u0110\u00e3 b\u00e1n';";
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
            using var reader = command.ExecuteReader();
            var tickets = new List<Ve>();
            while (reader.Read())
            {
                tickets.Add(new Ve
                {
                    MaVe = reader.GetInt32(0),
                    MaHoaDon = reader.GetInt32(1),
                    MaLichChieu = reader.GetInt32(2),
                    MaGhe = reader.GetInt32(3),
                    GiaVe = reader.GetDecimal(4),
                    NgayBan = reader.GetDateTime(5),
                    TrangThai = reader.GetString(6)
                });
            }
            return tickets;
        }

        public TicketSaleInvoice CreateInvoice(HoaDon invoice, IReadOnlyList<Ve> tickets)
        {
            if (tickets.Count == 0) throw new InvalidOperationException("Select at least one seat.");
            if (tickets.Select(ticket => ticket.MaGhe).Distinct().Count() != tickets.Count)
                throw new InvalidOperationException("The selected seats contain duplicate IDs.");

            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                int showtimeId = tickets[0].MaLichChieu;
                int roomId;
                int soldTicketCount;
                int roomCapacity;
                DateTime startTime;
                decimal basePrice;
                const string showtimeSql = "SELECT l.MaPhong, l.GioBatDau, l.GiaVeGoc, l.SoVeDaBan, p.SoGhe FROM LichChieu l WITH (UPDLOCK, HOLDLOCK) JOIN PhongChieu p ON p.MaPhong = l.MaPhong WHERE l.MaLichChieu = @id;";
                using (var command = new SqlCommand(showtimeSql, connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
                    using var reader = command.ExecuteReader();
                    if (!reader.Read()) throw new InvalidOperationException("Showtime not found.");
                    roomId = reader.GetInt32(0);
                    startTime = reader.GetDateTime(1);
                    basePrice = reader.GetDecimal(2);
                    soldTicketCount = reader.GetInt32(3);
                    roomCapacity = reader.GetInt32(4);
                }

                if (tickets.Any(ticket => ticket.MaLichChieu != showtimeId))
                    throw new InvalidOperationException("All tickets in an invoice must belong to the same showtime.");
                if (startTime <= DateTime.Now) throw new InvalidOperationException("The showtime has already started.");
                if (soldTicketCount + tickets.Count > roomCapacity) throw new InvalidOperationException("There are not enough seats available.");

                string seatParameters = string.Join(",", tickets.Select((_, index) => $"@seat{index}"));
                string seatSql = $"SELECT MaGhe, GiaPhuThu, TrangThai FROM Ghe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @room AND MaGhe IN ({seatParameters});";
                var seatSurcharges = new Dictionary<int, decimal>();
                var seatStatuses = new Dictionary<int, string>();
                using (var command = new SqlCommand(seatSql, connection, transaction))
                {
                    command.Parameters.Add("@room", SqlDbType.Int).Value = roomId;
                    for (int index = 0; index < tickets.Count; index++)
                        command.Parameters.Add($"@seat{index}", SqlDbType.Int).Value = tickets[index].MaGhe;
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        int seatId = reader.GetInt32(0);
                        seatSurcharges[seatId] = reader.GetDecimal(1);
                        seatStatuses[seatId] = reader.GetString(2);
                    }
                }
                if (seatSurcharges.Count != tickets.Count)
                    throw new InvalidOperationException("A selected seat does not belong to the showtime room.");
                if (seatStatuses.Values.Any(status => status != "Tr\u1ed1ng"))
                    throw new InvalidOperationException("A selected seat is unavailable.");

                string soldSql = $"SELECT COUNT(1) FROM Ve WITH (UPDLOCK, HOLDLOCK) WHERE MaLichChieu = @id AND TrangThai = N'\u0110\u00e3 b\u00e1n' AND MaGhe IN ({seatParameters});";
                using (var command = new SqlCommand(soldSql, connection, transaction))
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
                    for (int index = 0; index < tickets.Count; index++)
                        command.Parameters.Add($"@seat{index}", SqlDbType.Int).Value = tickets[index].MaGhe;
                    if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("A selected seat has already been sold.");
                }

                var savedTickets = tickets.Select(ticket => new Ve
                {
                    MaLichChieu = showtimeId,
                    MaGhe = ticket.MaGhe,
                    GiaVe = basePrice + seatSurcharges[ticket.MaGhe],
                    NgayBan = invoice.NgayLap,
                    TrangThai = "\u0110\u00e3 b\u00e1n"
                }).ToList();
                invoice.TongTien = savedTickets.Sum(ticket => ticket.GiaVe);

                const string invoiceSql = "INSERT INTO HoaDon (MaNhanVien, NgayLap, TongTien, PhuongThucTT, GhiChu) OUTPUT INSERTED.MaHoaDon VALUES (@staff, @date, @total, @method, @note);";
                using (var command = new SqlCommand(invoiceSql, connection, transaction))
                {
                    command.Parameters.Add("@staff", SqlDbType.Int).Value = invoice.MaNhanVien;
                    command.Parameters.Add("@date", SqlDbType.DateTime).Value = invoice.NgayLap;
                    var total = command.Parameters.Add("@total", SqlDbType.Decimal);
                    total.Precision = 18;
                    total.Scale = 0;
                    total.Value = invoice.TongTien;
                    command.Parameters.Add("@method", SqlDbType.NVarChar, 50).Value = invoice.PhuongThucTT;
                    command.Parameters.Add("@note", SqlDbType.NVarChar, 255).Value = invoice.GhiChu;
                    invoice.MaHoaDon = Convert.ToInt32(command.ExecuteScalar());
                }

                const string ticketSql = "INSERT INTO Ve (MaHoaDon, MaLichChieu, MaGhe, GiaVe, NgayBan, TrangThai) OUTPUT INSERTED.MaVe VALUES (@invoice, @showtime, @seat, @price, @date, N'\u0110\u00e3 b\u00e1n');";
                foreach (var ticket in savedTickets)
                {
                    using var command = new SqlCommand(ticketSql, connection, transaction);
                    command.Parameters.Add("@invoice", SqlDbType.Int).Value = invoice.MaHoaDon;
                    command.Parameters.Add("@showtime", SqlDbType.Int).Value = ticket.MaLichChieu;
                    command.Parameters.Add("@seat", SqlDbType.Int).Value = ticket.MaGhe;
                    var price = command.Parameters.Add("@price", SqlDbType.Decimal);
                    price.Precision = 18;
                    price.Scale = 0;
                    price.Value = ticket.GiaVe;
                    command.Parameters.Add("@date", SqlDbType.DateTime).Value = ticket.NgayBan;
                    ticket.MaVe = Convert.ToInt32(command.ExecuteScalar());
                    ticket.MaHoaDon = invoice.MaHoaDon;
                }

                using (var command = new SqlCommand("UPDATE LichChieu SET SoVeDaBan = SoVeDaBan + @count WHERE MaLichChieu = @id AND SoVeDaBan + @count <= @capacity;", connection, transaction))
                {
                    command.Parameters.Add("@count", SqlDbType.Int).Value = savedTickets.Count;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = showtimeId;
                    command.Parameters.Add("@capacity", SqlDbType.Int).Value = roomCapacity;
                    if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("There are not enough seats available.");
                }

                transaction.Commit();
                return new TicketSaleInvoice { Invoice = invoice, Tickets = savedTickets };
            }
            catch
            {
                try { transaction.Rollback(); } catch { }
                throw;
            }
        }
    }
}
