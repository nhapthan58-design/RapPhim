using Microsoft.Data.SqlClient;
using System.Data;
using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// SQL Server repository for seat layout. Reads/writes the same Ghe table used by SqlTicketSalesRepository.
    /// Seats are matched by (MaPhong, TenGhe), not by a locally generated identity.
    /// </summary>
    public sealed class SqlGheRepository : IRepository<Ghe>
    {
        private readonly string _connectionString;

        public SqlGheRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public bool HasData()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM Ghe) THEN 1 ELSE 0 END;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public List<Ghe> LoadAll()
        {
            const string sql = @"SELECT MaGhe, MaPhong, TenGhe, HangGhe, SoCot, LoaiGhe, GiaPhuThu, TrangThai
                                 FROM Ghe ORDER BY MaPhong, HangGhe, SoCot;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            var result = new List<Ghe>();
            while (rd.Read())
            {
                result.Add(new Ghe
                {
                    MaGhe = rd.GetInt32(0),
                    MaPhong = rd.GetInt32(1),
                    TenGhe = rd.GetString(2),
                    HangGhe = rd.GetString(3),
                    SoCot = rd.GetInt32(4),
                    LoaiGhe = rd.GetString(5),
                    GiaPhuThu = rd.GetDecimal(6),
                    TrangThai = rd.GetString(7)
                });
            }
            return result;
        }

        /// <summary>
        /// Insert missing seats and update metadata of existing seats.
        /// Does not delete seats or change their identity IDs / sold-ticket references.
        /// </summary>
        public void SaveAll(IEnumerable<Ghe> items)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM Ghe WHERE MaPhong = @MaPhong AND TenGhe = @TenGhe)
BEGIN
    UPDATE Ghe
       SET HangGhe = @HangGhe, SoCot = @SoCot, LoaiGhe = @LoaiGhe,
           GiaPhuThu = @GiaPhuThu, TrangThai = @TrangThai
     WHERE MaPhong = @MaPhong AND TenGhe = @TenGhe;
END
ELSE
BEGIN
    INSERT INTO Ghe (MaPhong, TenGhe, HangGhe, SoCot, LoaiGhe, GiaPhuThu, TrangThai)
    VALUES (@MaPhong, @TenGhe, @HangGhe, @SoCot, @LoaiGhe, @GiaPhuThu, @TrangThai);
END";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                foreach (var ghe in items)
                {
                    using var cmd = new SqlCommand(sql, conn, tx);
                    AddSeatParameters(cmd, ghe);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }

        /// <summary>
        /// Replaces all seats for a specific room (only call when the room has no sold tickets).
        /// </summary>
        public void ReplaceSeatsForRoom(int maPhong, IEnumerable<Ghe> newSeats)
        {
            const string deleteSql = "DELETE FROM Ghe WHERE MaPhong = @MaPhong;";
            const string insertSql = @"
INSERT INTO Ghe (MaPhong, TenGhe, HangGhe, SoCot, LoaiGhe, GiaPhuThu, TrangThai)
OUTPUT INSERTED.MaGhe
VALUES (@MaPhong, @TenGhe, @HangGhe, @SoCot, @LoaiGhe, @GiaPhuThu, @TrangThai);";

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var delCmd = new SqlCommand(deleteSql, conn, tx))
                {
                    delCmd.Parameters.Add("@MaPhong", SqlDbType.Int).Value = maPhong;
                    delCmd.ExecuteNonQuery();
                }

                foreach (var ghe in newSeats)
                {
                    ghe.MaPhong = maPhong;
                    using var insCmd = new SqlCommand(insertSql, conn, tx);
                    AddSeatParameters(insCmd, ghe);
                    ghe.MaGhe = Convert.ToInt32(insCmd.ExecuteScalar());
                }

                tx.Commit();
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }

        private static void AddSeatParameters(SqlCommand cmd, Ghe ghe)
        {
            cmd.Parameters.Add("@MaPhong", SqlDbType.Int).Value = ghe.MaPhong;
            cmd.Parameters.Add("@TenGhe", SqlDbType.VarChar, 10).Value = ghe.TenGhe;
            cmd.Parameters.Add("@HangGhe", SqlDbType.VarChar, 5).Value = ghe.HangGhe;
            cmd.Parameters.Add("@SoCot", SqlDbType.Int).Value = ghe.SoCot;
            cmd.Parameters.Add("@LoaiGhe", SqlDbType.NVarChar, 50).Value = ghe.LoaiGhe;
            var extra = cmd.Parameters.Add("@GiaPhuThu", SqlDbType.Decimal);
            extra.Precision = 18;
            extra.Scale = 0;
            extra.Value = ghe.GiaPhuThu;
            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = ghe.TrangThai;
        }
    }
}
