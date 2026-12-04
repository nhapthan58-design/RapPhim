using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Login. With SQL Server (connection.txt / RAPPHIM_CONN configured): checks the NhanVien table.
    /// Without SQL Server: uses demo accounts that mirror the sample data in RapPhim_Database.sql
    /// (same usernames, passwords and employee ids) so the app still runs on any machine.
    /// </summary>
    public static class XacThucService
    {
        // Keep in sync with RapPhim_Database.sql: admin/admin123 (id 1), staff1/123456 (id 2), staff2/123456 (id 3).
        private static readonly (int Ma, string Ten, string MatKhau, string HoTen, string VaiTro)[] TaiKhoanDemo =
        {
            (1, "admin",  "admin123", "Manager (demo)", PhienDangNhap.VAI_TRO_QUAN_LY),
            (2, "staff1", "123456",   "Staff 1 (demo)", PhienDangNhap.VAI_TRO_NHAN_VIEN),
            (3, "staff2", "123456",   "Staff 2 (demo)", PhienDangNhap.VAI_TRO_NHAN_VIEN),
        };

        /// <summary>Returns the account if the login is correct; otherwise returns null and writes the reason to <paramref name="loi"/>.</summary>
        public static TaiKhoan? DangNhap(string tenDangNhap, string matKhau, out string loi) =>
            DangNhap(tenDangNhap, matKhau, CauHinhLuuTru.LayConnectionString(), out loi);

        /// <summary>
        /// Testable overload: <paramref name="connectionString"/> = null/empty forces demo mode.
        /// </summary>
        public static TaiKhoan? DangNhap(string tenDangNhap, string matKhau, string? connectionString, out string loi)
        {
            loi = "";
            tenDangNhap = tenDangNhap.Trim();

            if (string.IsNullOrWhiteSpace(connectionString))
                return DangNhapDemo(tenDangNhap, matKhau, out loi);

            var repo = new NhanVienRepository(connectionString);
            BanGhiDangNhap? ban = repo.TimTheoTenDangNhap(tenDangNhap);

            if (ban == null || !MatKhauHelper.Khop(ban.MatKhauDaLuu, matKhau))
            {
                loi = "Incorrect username or password.";
                return null;
            }

            if (!string.Equals(ban.TaiKhoan.TrangThai, PhienDangNhap.TRANG_THAI_HOAT_DONG, StringComparison.OrdinalIgnoreCase))
            {
                loi = "This account is locked. Please contact a Manager.";
                return null;
            }

            // Password is still plain text (sample data) -> upgrade it to a hash on the first successful login.
            if (!MatKhauHelper.LaDaBam(ban.MatKhauDaLuu))
            {
                try { repo.CapNhatMatKhau(ban.TaiKhoan.MaNhanVien, MatKhauHelper.Bam(matKhau)); }
                catch (Exception) { /* do not block the login if the upgrade fails */ }
            }

            return ban.TaiKhoan;
        }

        private static TaiKhoan? DangNhapDemo(string ten, string matKhau, out string loi)
        {
            foreach (var t in TaiKhoanDemo)
            {
                if (string.Equals(t.Ten, ten, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(t.MatKhau, matKhau, StringComparison.Ordinal))
                {
                    loi = "";
                    return new TaiKhoan
                    {
                        MaNhanVien = t.Ma,
                        TenDangNhap = t.Ten,
                        HoTen = t.HoTen,
                        VaiTro = t.VaiTro,
                        TrangThai = PhienDangNhap.TRANG_THAI_HOAT_DONG
                    };
                }
            }
            loi = "Incorrect username or password.";
            return null;
        }
    }
}
