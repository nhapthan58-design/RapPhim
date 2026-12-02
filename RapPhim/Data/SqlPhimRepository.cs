using System.Data;
using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// SQL Server repository for movies (table Phim).
    /// </summary>
    public sealed class SqlPhimRepository : IRepository<Phim>
    {
        private readonly string _connectionString;

        public SqlPhimRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public bool HasData()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM Phim) THEN 1 ELSE 0 END;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public List<Phim> LoadAll()
        {
            const string sql = @"SELECT MaPhim, TenPhim, ThoiLuong, TheLoai, DaoDien, NgayKhoiChieu, PosterPath, MoTa, TrangThai
                                 FROM Phim ORDER BY MaPhim;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            var list = new List<Phim>();
            while (rd.Read())
            {
                list.Add(new Phim
                {
                    MaPhim = rd.GetInt32(0),
                    TenPhim = rd.GetString(1),
                    ThoiLuong = rd.GetInt32(2),
                    TheLoai = rd.IsDBNull(3) ? string.Empty : rd.GetString(3),
                    DaoDien = rd.IsDBNull(4) ? string.Empty : rd.GetString(4),
                    NgayKhoiChieu = rd.IsDBNull(5) ? null : rd.GetDateTime(5),
                    PosterPath = rd.IsDBNull(6) ? string.Empty : rd.GetString(6),
                    MoTa = rd.IsDBNull(7) ? string.Empty : rd.GetString(7),
                    TrangThai = rd.IsDBNull(8) ? "Now Showing" : rd.GetString(8)
                });
            }
            return list;
        }

        public Phim Insert(Phim phim)
        {
            const string sql = @"
INSERT INTO Phim (TenPhim, ThoiLuong, TheLoai, DaoDien, NgayKhoiChieu, PosterPath, MoTa, TrangThai)
OUTPUT INSERTED.MaPhim
VALUES (@TenPhim, @ThoiLuong, @TheLoai, @DaoDien, @NgayKhoiChieu, @PosterPath, @MoTa, @TrangThai);";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddParameters(cmd, phim);
            phim.MaPhim = Convert.ToInt32(cmd.ExecuteScalar());
            return phim;
        }

        public void Update(Phim phim)
        {
            const string sql = @"
UPDATE Phim
SET TenPhim = @TenPhim, ThoiLuong = @ThoiLuong, TheLoai = @TheLoai, DaoDien = @DaoDien,
    NgayKhoiChieu = @NgayKhoiChieu, PosterPath = @PosterPath, MoTa = @MoTa, TrangThai = @TrangThai
WHERE MaPhim = @MaPhim;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MaPhim", SqlDbType.Int).Value = phim.MaPhim;
            AddParameters(cmd, phim);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int maPhim)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Phim WHERE MaPhim = @MaPhim;", conn);
            cmd.Parameters.Add("@MaPhim", SqlDbType.Int).Value = maPhim;
            cmd.ExecuteNonQuery();
        }

        public void SaveAll(IEnumerable<Phim> items)
        {
            foreach (var phim in items)
            {
                if (phim.MaPhim <= 0) Insert(phim);
                else Update(phim);
            }
        }

        private static void AddParameters(SqlCommand cmd, Phim phim)
        {
            cmd.Parameters.Add("@TenPhim", SqlDbType.NVarChar, 200).Value = phim.TenPhim;
            cmd.Parameters.Add("@ThoiLuong", SqlDbType.Int).Value = phim.ThoiLuong;
            cmd.Parameters.Add("@TheLoai", SqlDbType.NVarChar, 100).Value = phim.TheLoai;
            cmd.Parameters.Add("@DaoDien", SqlDbType.NVarChar, 100).Value = (object?)phim.DaoDien ?? DBNull.Value;
            cmd.Parameters.Add("@NgayKhoiChieu", SqlDbType.Date).Value = (object?)phim.NgayKhoiChieu?.Date ?? DBNull.Value;
            cmd.Parameters.Add("@PosterPath", SqlDbType.NVarChar, 500).Value = (object?)phim.PosterPath ?? DBNull.Value;
            cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, -1).Value = (object?)phim.MoTa ?? DBNull.Value;
            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = phim.TrangThai;
        }
    }
}
