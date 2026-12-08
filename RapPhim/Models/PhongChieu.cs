namespace RapPhim.Models
{
    public class PhongChieu
    {
        public int MaPhong { get; set; }
        public string TenPhong { get; set; } = string.Empty;
        public int SoGhe { get; set; }
        public string LoaiPhong { get; set; } = "2D"; // "2D", "3D", "IMAX", "VIP"
        public int SoHang { get; set; } = 8;
        public int SoCot { get; set; } = 10;
        public string TrangThai { get; set; } = "Hoạt động"; // "Hoạt động" (Active), "Bảo trì" (Maintenance)

        public override string ToString()
        {
            return $"{TenPhong} ({SoGhe} seats)";
        }
    }
}
