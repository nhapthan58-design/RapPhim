using System.Data;
using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// SQL Server repository for screening rooms (table PhongChieu).
    /// </summary>
    public sealed class SqlPhongChieuRepository : IRepository<PhongChieu>
    {
        private readonly string _connectionString;

        public SqlPhongChieuRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public bool HasData()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT CASE WHEN EXISTS (SELECT 1 FROM PhongChieu) THEN 1 ELSE 0 END;", conn);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public List<PhongChieu> LoadAll()
        {
            const string sql = @"SELECT MaPhong, TenPhong, LoaiPhong, SoHang, SoCot, SoGhe, TrangThai
                                 FROM PhongChieu ORDER BY MaPhong;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var rd = cmd.ExecuteReader();

            var list = new List<PhongChieu>();
            while (rd.Read())
            {
                list.Add(new PhongChieu
                {
                    MaPhong = rd.GetInt32(0),
                    TenPhong = rd.GetString(1),
                    LoaiPhong = rd.IsDBNull(2) ? "2D" : rd.GetString(2),
                    SoHang = rd.GetInt32(3),
                    SoCot = rd.GetInt32(4),
                    SoGhe = rd.GetInt32(5),
                    TrangThai = rd.IsDBNull(6) ? "Hoạt động" : rd.GetString(6)
                });
            }
            return list;
        }

        public PhongChieu Insert(PhongChieu phong)
        {
            const string sql = @"
INSERT INTO PhongChieu (TenPhong, LoaiPhong, SoHang, SoCot, SoGhe, TrangThai)
OUTPUT INSERTED.MaPhong
VALUES (@TenPhong, @LoaiPhong, @SoHang, @SoCot, @SoGhe, @TrangThai);";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            AddParameters(cmd, phong);
            phong.MaPhong = Convert.ToInt32(cmd.ExecuteScalar());
            return phong;
        }

        public void Update(PhongChieu phong)
        {
            const string sql = @"
UPDATE PhongChieu
SET TenPhong = @TenPhong, LoaiPhong = @LoaiPhong, SoHang = @SoHang,
    SoCot = @SoCot, SoGhe = @SoGhe, TrangThai = @TrangThai
WHERE MaPhong = @MaPhong;";
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MaPhong", SqlDbType.Int).Value = phong.MaPhong;
            AddParameters(cmd, phong);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int maPhong)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM PhongChieu WHERE MaPhong = @MaPhong;", conn);
            cmd.Parameters.Add("@MaPhong", SqlDbType.Int).Value = maPhong;
            cmd.ExecuteNonQuery();
        }

        public void SaveAll(IEnumerable<PhongChieu> items)
        {
            foreach (var phong in items)
            {
                if (phong.MaPhong <= 0) Insert(phong);
                else Update(phong);
            }
        }

        private static void AddParameters(SqlCommand cmd, PhongChieu phong)
        {
            cmd.Parameters.Add("@TenPhong", SqlDbType.NVarChar, 100).Value = phong.TenPhong;
            cmd.Parameters.Add("@LoaiPhong", SqlDbType.NVarChar, 50).Value = phong.LoaiPhong;
            cmd.Parameters.Add("@SoHang", SqlDbType.Int).Value = phong.SoHang;
            cmd.Parameters.Add("@SoCot", SqlDbType.Int).Value = phong.SoCot;
            cmd.Parameters.Add("@SoGhe", SqlDbType.Int).Value = phong.SoGhe;
            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = phong.TrangThai;
        }
    }
}
