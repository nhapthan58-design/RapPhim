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
                    NgayKhoiChieu = rd.IsDBNull(5) ? DateTime.Today : rd.GetDateTime(5),
                    PosterPath = rd.IsDBNull(6) ? string.Empty : rd.GetString(6),
                    MoTa = rd.IsDBNull(7) ? string.Empty : rd.GetString(7),
                    TrangThai = rd.IsDBNull(8) ? "Now Showing" : rd.GetString(8)
                });
            }
            return list;
        }

        public IReadOnlyList<PhongChieu> LayDanhSachPhong()
        {
            const string sql = "SELECT MaPhong, TenPhong, SoGhe, SoHang, SoCot, LoaiPhong, TrangThai FROM PhongChieu ORDER BY MaPhong;";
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
                    SoHang = rd.GetInt32(3),
                    SoCot = rd.GetInt32(4),
                    LoaiPhong = rd.IsDBNull(5) ? "2D" : rd.GetString(5),
                    TrangThai = rd.IsDBNull(6) ? "Hoạt động" : rd.GetString(6)
                });
            }
            return list;
        }
    }
}
