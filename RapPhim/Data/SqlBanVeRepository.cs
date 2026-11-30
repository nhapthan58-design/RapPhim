using System.Data;
using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    public sealed class SqlBanVeRepository : IBanVeRepository
    {
        public bool CapNhatSoVeTrongGiaoDich => true;
        private readonly string _connectionString;

        public SqlBanVeRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public decimal LayGiaGoc(int maLichChieu)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT GiaVeGoc FROM LichChieu WHERE MaLichChieu = @id;", conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
            object? value = cmd.ExecuteScalar();
            if (value == null || value == DBNull.Value) throw new InvalidOperationException("Showtime not found.");
            return Convert.ToDecimal(value);
        }

        public IReadOnlyList<Ve> LayVeDaBan(int maLichChieu)
        {
            const string sql = "SELECT MaVe, MaHoaDon, MaLichChieu, MaGhe, GiaVe, NgayBan, TrangThai FROM Ve WHERE MaLichChieu = @id AND TrangThai = N'\u0110\u00e3 b\u00e1n';";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
            using var rd = cmd.ExecuteReader();
            var result = new List<Ve>();
            while (rd.Read()) result.Add(new Ve
            {
                MaVe = rd.GetInt32(0), MaHoaDon = rd.GetInt32(1), MaLichChieu = rd.GetInt32(2),
                MaGhe = rd.GetInt32(3), GiaVe = rd.GetDecimal(4), NgayBan = rd.GetDateTime(5), TrangThai = rd.GetString(6)
            });
            return result;
        }

        public BanVeHoaDon TaoHoaDon(HoaDon hoaDon, IReadOnlyList<Ve> ve)
        {
            if (ve.Count == 0) throw new InvalidOperationException("No seats selected.");
            if (ve.Select(x => x.MaGhe).Distinct().Count() != ve.Count) throw new InvalidOperationException("Duplicate seat id.");
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                int maLichChieu = ve[0].MaLichChieu;
                int maPhong;
                int soVeDaBan;
                int soGhePhong;
                DateTime gioBatDau;
                decimal giaVeGoc;
                const string showSql = "SELECT l.MaPhong, l.GioBatDau, l.GiaVeGoc, l.SoVeDaBan, p.SoGhe FROM LichChieu l WITH (UPDLOCK, HOLDLOCK) JOIN PhongChieu p ON p.MaPhong = l.MaPhong WHERE l.MaLichChieu = @id;";
                using (var cmd = new SqlCommand(showSql, conn, tx))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
                    using var rd = cmd.ExecuteReader();
                    if (!rd.Read()) throw new InvalidOperationException("Showtime not found.");
                    maPhong = rd.GetInt32(0); gioBatDau = rd.GetDateTime(1); giaVeGoc = rd.GetDecimal(2);
                    soVeDaBan = rd.GetInt32(3); soGhePhong = rd.GetInt32(4);
                }
                if (ve.Any(x => x.MaLichChieu != maLichChieu)) throw new InvalidOperationException("Tickets must belong to one showtime.");
                if (gioBatDau <= DateTime.Now) throw new InvalidOperationException("Showtime has started.");
                if (soVeDaBan + ve.Count > soGhePhong) throw new InvalidOperationException("Not enough seats.");

                string seatParams = string.Join(",", ve.Select((_, i) => $"@g{i}"));
                string seatSql = $"SELECT MaGhe, GiaPhuThu, TrangThai FROM Ghe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhong = @room AND MaGhe IN ({seatParams});";
                var seats = new Dictionary<int, (decimal Extra, string Status)>();
                using (var cmd = new SqlCommand(seatSql, conn, tx))
                {
                    cmd.Parameters.Add("@room", SqlDbType.Int).Value = maPhong;
                    for (int i = 0; i < ve.Count; i++) cmd.Parameters.Add($"@g{i}", SqlDbType.Int).Value = ve[i].MaGhe;
                    using var rd = cmd.ExecuteReader();
                    while (rd.Read()) seats[rd.GetInt32(0)] = (rd.GetDecimal(1), rd.GetString(2));
                }
                if (seats.Count != ve.Count) throw new InvalidOperationException("A selected seat is outside this room.");
                if (seats.Values.Any(x => x.Status != "Tr\u1ed1ng")) throw new InvalidOperationException("A selected seat is unavailable.");
                string soldSql = $"SELECT COUNT(1) FROM Ve WITH (UPDLOCK, HOLDLOCK) WHERE MaLichChieu = @id AND TrangThai = N'\u0110\u00e3 b\u00e1n' AND MaGhe IN ({seatParams});";
                using (var cmd = new SqlCommand(soldSql, conn, tx))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
                    for (int i = 0; i < ve.Count; i++) cmd.Parameters.Add($"@g{i}", SqlDbType.Int).Value = ve[i].MaGhe;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) throw new InvalidOperationException("A selected seat has already been sold.");
                }

                var tickets = ve.Select(x => new Ve { MaLichChieu = maLichChieu, MaGhe = x.MaGhe, GiaVe = giaVeGoc + seats[x.MaGhe].Extra, NgayBan = hoaDon.NgayLap, TrangThai = "\u0110\u00e3 b\u00e1n" }).ToList();
                hoaDon.TongTien = tickets.Sum(x => x.GiaVe);
                const string invoiceSql = "INSERT INTO HoaDon (MaNhanVien, NgayLap, TongTien, PhuongThucTT, GhiChu) OUTPUT INSERTED.MaHoaDon VALUES (@staff, @date, @total, @method, @note);";
                using (var cmd = new SqlCommand(invoiceSql, conn, tx))
                {
                    cmd.Parameters.Add("@staff", SqlDbType.Int).Value = hoaDon.MaNhanVien;
                    cmd.Parameters.Add("@date", SqlDbType.DateTime).Value = hoaDon.NgayLap;
                    var total = cmd.Parameters.Add("@total", SqlDbType.Decimal); total.Precision = 18; total.Scale = 0; total.Value = hoaDon.TongTien;
                    cmd.Parameters.Add("@method", SqlDbType.NVarChar, 50).Value = hoaDon.PhuongThucTT;
                    cmd.Parameters.Add("@note", SqlDbType.NVarChar, 255).Value = hoaDon.GhiChu;
                    hoaDon.MaHoaDon = Convert.ToInt32(cmd.ExecuteScalar());
                }
                const string ticketSql = "INSERT INTO Ve (MaHoaDon, MaLichChieu, MaGhe, GiaVe, NgayBan, TrangThai) OUTPUT INSERTED.MaVe VALUES (@invoice, @show, @seat, @price, @date, N'\u0110\u00e3 b\u00e1n');";
                foreach (var ticket in tickets)
                {
                    using var cmd = new SqlCommand(ticketSql, conn, tx);
                    cmd.Parameters.Add("@invoice", SqlDbType.Int).Value = hoaDon.MaHoaDon;
                    cmd.Parameters.Add("@show", SqlDbType.Int).Value = ticket.MaLichChieu;
                    cmd.Parameters.Add("@seat", SqlDbType.Int).Value = ticket.MaGhe;
                    var price = cmd.Parameters.Add("@price", SqlDbType.Decimal); price.Precision = 18; price.Scale = 0; price.Value = ticket.GiaVe;
                    cmd.Parameters.Add("@date", SqlDbType.DateTime).Value = ticket.NgayBan;
                    ticket.MaVe = Convert.ToInt32(cmd.ExecuteScalar()); ticket.MaHoaDon = hoaDon.MaHoaDon;
                }
                using (var cmd = new SqlCommand("UPDATE LichChieu SET SoVeDaBan = SoVeDaBan + @count WHERE MaLichChieu = @id AND SoVeDaBan + @count <= @capacity;", conn, tx))
                {
                    cmd.Parameters.Add("@count", SqlDbType.Int).Value = tickets.Count;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
                    cmd.Parameters.Add("@capacity", SqlDbType.Int).Value = soGhePhong;
                    if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Not enough seats.");
                }
                tx.Commit();
                return new BanVeHoaDon { HoaDon = hoaDon, Ve = tickets };
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }
    }
}
