using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Login. With SQL Server (connection.txt / RAPPHIM_CONN configured): checks the NhanVien table.
    /// Without SQL Server: uses a few demo accounts so the app still runs on any machine (same idea as the team's JSON fallback).
    /// </summary>
    public static class XacThucService
    {
        private static readonly (string Ten, string MatKhau, string HoTen, string VaiTro)[] TaiKhoanDemo =
        {
            ("admin",     "admin123", "Manager (demo)",   PhienDangNhap.VAI_TRO_QUAN_LY),
            ("nhanvien1", "123456",   "Staff (demo)", PhienDangNhap.VAI_TRO_NHAN_VIEN),
        };

        /// <summary>Returns the account if the login is correct; otherwise returns null and writes the reason to <paramref name="loi"/>.</summary>
        public static TaiKhoan? DangNhap(string tenDangNhap, string matKhau, out string loi)
        {
            loi = "";
            tenDangNhap = tenDangNhap.Trim();

            string? conn = CauHinhLuuTru.LayConnectionString();
            if (string.IsNullOrWhiteSpace(conn))
                return DangNhapDemo(tenDangNhap, matKhau, out loi);

            var repo = new NhanVienRepository(conn);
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
                        MaNhanVien = 0,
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
