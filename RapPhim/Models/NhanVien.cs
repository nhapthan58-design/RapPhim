namespace RapPhim.Models
{
    public class NhanVien
    {
        public int MaNhanVien { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string VaiTro { get; set; } = "NhanVien"; // "QuanLy", "NhanVien"
        public string TrangThai { get; set; } = "HoatDong";

        public override string ToString() => $"{HoTen} ({VaiTro})";
    }
}
