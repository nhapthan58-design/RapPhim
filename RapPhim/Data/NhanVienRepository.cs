using Microsoft.Data.SqlClient;
using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>Login record: account info + the password stored in the database.</summary>
    public sealed record BanGhiDangNhap(TaiKhoan TaiKhoan, string MatKhauDaLuu);

    /// <summary>Data access for dbo.NhanVien (SQL Server). All statements are parameterized (no string concatenation).</summary>
    public class NhanVienRepository
    {
        private const string CAC_COT = "MaNhanVien, TenDangNhap, HoTen, SoDienThoai, Email, VaiTro, TrangThai";
        private readonly string _connectionString;

        public NhanVienRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private static object GiaTri(string? s) =>
            string.IsNullOrWhiteSpace(s) ? DBNull.Value : s.Trim();

        private static TaiKhoan Doc(SqlDataReader r) => new TaiKhoan
        {
            MaNhanVien = r.GetInt32(r.GetOrdinal("MaNhanVien")),
            TenDangNhap = r.GetString(r.GetOrdinal("TenDangNhap")),
            HoTen = r.GetString(r.GetOrdinal("HoTen")),
            SoDienThoai = r.IsDBNull(r.GetOrdinal("SoDienThoai")) ? null : r.GetString(r.GetOrdinal("SoDienThoai")),
            Email = r.IsDBNull(r.GetOrdinal("Email")) ? null : r.GetString(r.GetOrdinal("Email")),
            VaiTro = r.GetString(r.GetOrdinal("VaiTro")),
            TrangThai = r.GetString(r.GetOrdinal("TrangThai"))
        };

        public BanGhiDangNhap? TimTheoTenDangNhap(string tenDangNhap)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT " + CAC_COT + ", MatKhau FROM dbo.NhanVien WHERE TenDangNhap = @ten", conn);
            cmd.Parameters.AddWithValue("@ten", tenDangNhap);
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new BanGhiDangNhap(Doc(r), r.GetString(r.GetOrdinal("MatKhau")));
        }

        public List<TaiKhoan> LayTatCa()
        {
            var ds = new List<TaiKhoan>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT " + CAC_COT + " FROM dbo.NhanVien ORDER BY MaNhanVien", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) ds.Add(Doc(r));
            return ds;
        }

        public bool TonTaiTenDangNhap(string tenDangNhap)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.NhanVien WHERE TenDangNhap = @ten", conn);
            cmd.Parameters.AddWithValue("@ten", tenDangNhap);
            conn.Open();
            return (int)cmd.ExecuteScalar()! > 0;
        }

        /// <summary>Number of active Managers, excluding the employee whose id = maLoaiTru.</summary>
        public int DemQuanLyHoatDongKhac(int maLoaiTru)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.NhanVien " +
                "WHERE VaiTro = N'QuanLy' AND TrangThai = N'HoatDong' AND MaNhanVien <> @ma", conn);
            cmd.Parameters.AddWithValue("@ma", maLoaiTru);
            conn.Open();
            return (int)cmd.ExecuteScalar()!;
        }

        public int Them(TaiKhoan tk, string matKhauDaBam)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.NhanVien (TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, VaiTro, TrangThai) " +
                "VALUES (@ten, @mk, @hoten, @sdt, @email, @vaitro, @trangthai); " +
                "SELECT CAST(SCOPE_IDENTITY() AS int);", conn);
            cmd.Parameters.AddWithValue("@ten", tk.TenDangNhap.Trim());
            cmd.Parameters.AddWithValue("@mk", matKhauDaBam);
            cmd.Parameters.AddWithValue("@hoten", tk.HoTen.Trim());
            cmd.Parameters.AddWithValue("@sdt", GiaTri(tk.SoDienThoai));
            cmd.Parameters.AddWithValue("@email", GiaTri(tk.Email));
            cmd.Parameters.AddWithValue("@vaitro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@trangthai", tk.TrangThai);
            conn.Open();
            return (int)cmd.ExecuteScalar()!;
        }

        public void Sua(TaiKhoan tk)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "UPDATE dbo.NhanVien SET HoTen = @hoten, SoDienThoai = @sdt, Email = @email, " +
                "VaiTro = @vaitro, TrangThai = @trangthai WHERE MaNhanVien = @ma", conn);
            cmd.Parameters.AddWithValue("@hoten", tk.HoTen.Trim());
            cmd.Parameters.AddWithValue("@sdt", GiaTri(tk.SoDienThoai));
            cmd.Parameters.AddWithValue("@email", GiaTri(tk.Email));
            cmd.Parameters.AddWithValue("@vaitro", tk.VaiTro);
            cmd.Parameters.AddWithValue("@trangthai", tk.TrangThai);
            cmd.Parameters.AddWithValue("@ma", tk.MaNhanVien);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void CapNhatMatKhau(int maNhanVien, string matKhauDaBam)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("UPDATE dbo.NhanVien SET MatKhau = @mk WHERE MaNhanVien = @ma", conn);
            cmd.Parameters.AddWithValue("@mk", matKhauDaBam);
            cmd.Parameters.AddWithValue("@ma", maNhanVien);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Deletes an employee. Returns false if the employee already has invoices (foreign key HoaDon -> NhanVien),
        /// in which case the status should be set to Khoa (locked) instead of deleting.
        /// </summary>
        public bool Xoa(int maNhanVien)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("DELETE FROM dbo.NhanVien WHERE MaNhanVien = @ma", conn);
                cmd.Parameters.AddWithValue("@ma", maNhanVien);
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return false;
            }
        }
    }
}
