using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// Read-only movie/room catalog read from the team database (tables Phim and PhongChieu).
    /// Only the columns the scheduler needs are read; this class never writes.
    /// Throws if the database cannot be reached.
    /// </summary>
    public class SqlDanhMucProvider : IDanhMucProvider
    {
        private readonly string _connectionString;

        public SqlDanhMucProvider(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string is required.", nameof(connectionString));
            _connectionString = connectionString;
        }

        public IReadOnlyList<Phim> LayDanhSachPhim()
        {
            const string sql = "SELECT MaPhim, TenPhim, ThoiLuong, TheLoai FROM Phim ORDER BY MaPhim;";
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
                    TheLoai = rd.IsDBNull(3) ? string.Empty : rd.GetString(3)
                });
            }
            return list;
        }

        public IReadOnlyList<PhongChieu> LayDanhSachPhong()
        {
            const string sql = "SELECT MaPhong, TenPhong, SoGhe FROM PhongChieu ORDER BY MaPhong;";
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
                    SoGhe = rd.GetInt32(2),
                    // SQL catalog currently provides total capacity only.
                    // Use at most 10 columns and derive enough rows for the full capacity.
                    SoCot = Math.Min(10, Math.Max(1, rd.GetInt32(2))),
                    SoHang = (int)Math.Ceiling(rd.GetInt32(2) / (double)Math.Min(10, Math.Max(1, rd.GetInt32(2))))
                });
            }
            return list;
        }
    }
}
