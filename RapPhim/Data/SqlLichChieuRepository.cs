using System.Data;
using Microsoft.Data.SqlClient;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Data
{
    /// <summary>
    /// SQL Server implementation of <see cref="ILichChieuRepository"/> for the team database (RapPhim_Database.sql).
    /// Table used: LichChieu (MaLichChieu, MaPhim, MaPhong, GioBatDau, GioKetThuc, SoVeDaBan); names/duration come from
    /// Phim and PhongChieu by JOIN. Column GiaVeGoc is owned by the payment module and is never touched here.
    /// Insert/Update run in a SERIALIZABLE transaction that re-checks the 15-minute room conflict with
    /// UPDLOCK/HOLDLOCK, so two machines can never both save overlapping showtimes. All queries are parameterized.
    /// </summary>
    public class SqlLichChieuRepository : ILichChieuRepository
    {
        private const int SQL_DEADLOCK = 1205;
        private const int SQL_FK_VIOLATION = 547;
        private const int MAX_RETRY = 3;

        private readonly string _connectionString;

        public SqlLichChieuRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        /// <summary>The database always exists once the team script has been run, so never seed sample data.</summary>
        public bool HasData() => true;

        /// <summary>Loads all showtimes. Throws if the database cannot be reached (callers show the error).</summary>
        public List<LichChieu> LoadAll()
        {
            const string sql = @"
SELECT l.MaLichChieu, l.MaPhim, l.MaPhong, l.GioBatDau, l.GioKetThuc, l.SoVeDaBan,
       p.TenPhim, p.ThoiLuong, r.TenPhong
FROM LichChieu l
JOIN Phim p ON p.MaPhim = l.MaPhim
JOIN PhongChieu r ON r.MaPhong = l.MaPhong
ORDER BY l.GioBatDau, l.MaLichChieu;";

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            var list = new List<LichChieu>();
            while (rd.Read()) list.Add(DocDong(rd));
            return list;
        }

        public LichChieu Insert(LichChieu item)
        {
            return ThucThiVoiRetry(() =>
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    KiemTraXungDot(conn, tx, item, boQuaMa: -1);

                    const string insert = @"
INSERT INTO LichChieu (MaPhim, MaPhong, GioBatDau, GioKetThuc, SoVeDaBan)
OUTPUT INSERTED.MaLichChieu
VALUES (@maPhim, @maPhong, @bd, @kt, @ve);";
                    using var cmd = new SqlCommand(insert, conn, tx);
                    GanThamSo(cmd, item);
                    int id = Convert.ToInt32(cmd.ExecuteScalar());

                    tx.Commit();
                    return LayTheoMa(conn, id) ?? throw new InvalidOperationException("Inserted showtime could not be read back.");
                }
                catch
                {
                    TryRollback(tx);
                    throw;
                }
            });
        }

        public void Update(LichChieu item)
        {
            ThucThiVoiRetry(() =>
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    KiemTraXungDot(conn, tx, item, boQuaMa: item.MaLichChieu);

                    const string update = @"
UPDATE LichChieu
SET MaPhim = @maPhim, MaPhong = @maPhong, GioBatDau = @bd, GioKetThuc = @kt, SoVeDaBan = @ve
WHERE MaLichChieu = @id;";
                    using var cmd = new SqlCommand(update, conn, tx);
                    GanThamSo(cmd, item);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = item.MaLichChieu;
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                        throw new KeyNotFoundException($"Showtime #{item.MaLichChieu} not found.");

                    tx.Commit();
                    return 0;
                }
                catch
                {
                    TryRollback(tx);
                    throw;
                }
            });
        }

        public void Delete(int maLichChieu)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                using var cmd = new SqlCommand("DELETE FROM LichChieu WHERE MaLichChieu = @id;", conn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = maLichChieu;
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == SQL_FK_VIOLATION)
            {
                throw new InvalidOperationException("This showtime already has tickets in the database and cannot be deleted.", ex);
            }
        }

        // =====================================================
        // INTERNALS
        // =====================================================

        /// <summary>
        /// Conflict check inside the caller's transaction. Same rule as LichChieuService.TimXungDot:
        /// new.start &lt; old.end + buffer AND new.end + buffer &gt; old.start, same room only.
        /// UPDLOCK + HOLDLOCK makes concurrent writers wait for each other instead of both passing the check.
        /// </summary>
        private static void KiemTraXungDot(SqlConnection conn, SqlTransaction tx, LichChieu item, int boQuaMa)
        {
            const string sql = @"
SELECT TOP 1 l.MaLichChieu, l.MaPhim, l.MaPhong, l.GioBatDau, l.GioKetThuc, l.SoVeDaBan,
       p.TenPhim, p.ThoiLuong, r.TenPhong
FROM LichChieu l WITH (UPDLOCK, HOLDLOCK)
JOIN Phim p ON p.MaPhim = l.MaPhim
JOIN PhongChieu r ON r.MaPhong = l.MaPhong
WHERE l.MaPhong = @maPhong
  AND l.MaLichChieu <> @boQua
  AND @bd < DATEADD(MINUTE, @buffer, l.GioKetThuc)
  AND DATEADD(MINUTE, @buffer, @kt) > l.GioBatDau
ORDER BY l.GioBatDau;";

            using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.Add("@maPhong", SqlDbType.Int).Value = item.MaPhong;
            cmd.Parameters.Add("@boQua", SqlDbType.Int).Value = boQuaMa;
            cmd.Parameters.Add("@bd", SqlDbType.DateTime).Value = item.GioBatDau;
            cmd.Parameters.Add("@kt", SqlDbType.DateTime).Value = item.GioKetThuc;
            cmd.Parameters.Add("@buffer", SqlDbType.Int).Value = LichChieuService.BUFFER_PHUT;

            using var rd = cmd.ExecuteReader();
            if (rd.Read()) throw new XungDotLichException(DocDong(rd));
        }

        private static LichChieu? LayTheoMa(SqlConnection conn, int id)
        {
            const string sql = @"
SELECT l.MaLichChieu, l.MaPhim, l.MaPhong, l.GioBatDau, l.GioKetThuc, l.SoVeDaBan,
       p.TenPhim, p.ThoiLuong, r.TenPhong
FROM LichChieu l
JOIN Phim p ON p.MaPhim = l.MaPhim
JOIN PhongChieu r ON r.MaPhong = l.MaPhong
WHERE l.MaLichChieu = @id;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            using var rd = cmd.ExecuteReader();
            return rd.Read() ? DocDong(rd) : null;
        }

        private static void GanThamSo(SqlCommand cmd, LichChieu item)
        {
            cmd.Parameters.Add("@maPhim", SqlDbType.Int).Value = item.MaPhim;
            cmd.Parameters.Add("@maPhong", SqlDbType.Int).Value = item.MaPhong;
            cmd.Parameters.Add("@bd", SqlDbType.DateTime).Value = item.GioBatDau;
            cmd.Parameters.Add("@kt", SqlDbType.DateTime).Value = item.GioKetThuc;
            cmd.Parameters.Add("@ve", SqlDbType.Int).Value = item.SoVeDaBan;
        }

        private static LichChieu DocDong(SqlDataReader rd) => new()
        {
            MaLichChieu = rd.GetInt32(0),
            MaPhim = rd.GetInt32(1),
            MaPhong = rd.GetInt32(2),
            GioBatDau = rd.GetDateTime(3),
            GioKetThuc = rd.GetDateTime(4),
            SoVeDaBan = rd.GetInt32(5),
            TenPhim = rd.GetString(6),
            ThoiLuongPhim = rd.GetInt32(7),
            TenPhong = rd.GetString(8)
        };

        private static void TryRollback(SqlTransaction tx)
        {
            try { tx.Rollback(); } catch (Exception) { /* connection already broken / transaction already completed */ }
        }

        /// <summary>Retry a few times when SQL Server picks this transaction as a deadlock victim.</summary>
        private static T ThucThiVoiRetry<T>(Func<T> action)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    return action();
                }
                catch (SqlException ex) when (ex.Number == SQL_DEADLOCK && attempt < MAX_RETRY)
                {
                    Thread.Sleep(50 * attempt);
                }
            }
        }
    }
}
