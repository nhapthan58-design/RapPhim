namespace RapPhim.Models
{
    /// <summary>Employee account info (NhanVien table). Intentionally does NOT contain the password.</summary>
    public class TaiKhoan
    {
        public int MaNhanVien { get; set; }
        public string TenDangNhap { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string VaiTro { get; set; } = "NhanVien";     // QuanLy | NhanVien
        public string TrangThai { get; set; } = "HoatDong";  // HoatDong | Khoa
    }
}
