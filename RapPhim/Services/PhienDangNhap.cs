using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Holds the currently logged-in user. Other forms use it to check permissions:
    ///   PhienDangNhap.LaQuanLy       -> true if the user is a Manager
    ///   PhienDangNhap.YeuCauQuanLy() -> shows a message and returns false if the user is NOT a Manager
    /// </summary>
    public static class PhienDangNhap
    {
        public const string VAI_TRO_QUAN_LY = "QuanLy";
        public const string VAI_TRO_NHAN_VIEN = "NhanVien";
        public const string TRANG_THAI_HOAT_DONG = "HoatDong";
        public const string TRANG_THAI_KHOA = "Khoa";

        public static TaiKhoan? NguoiDung { get; private set; }

        public static bool DaDangNhap => NguoiDung != null;

        public static bool LaQuanLy =>
            NguoiDung != null &&
            string.Equals(NguoiDung.VaiTro, VAI_TRO_QUAN_LY, StringComparison.OrdinalIgnoreCase);

        public static int MaNhanVien => NguoiDung?.MaNhanVien ?? 0;
        public static string HoTen => NguoiDung?.HoTen ?? "";

        public static void DatNguoiDung(TaiKhoan taiKhoan) => NguoiDung = taiKhoan;

        public static void DangXuat() => NguoiDung = null;

        /// <summary>Returns true for a Manager. Otherwise shows a message and returns false.</summary>
        public static bool YeuCauQuanLy(IWin32Window? owner = null)
        {
            if (LaQuanLy) return true;
            MessageBox.Show(owner, "This function is for Managers only.", "Access denied",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
