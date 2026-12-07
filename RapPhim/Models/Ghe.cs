namespace RapPhim.Models
{
    public class Ghe
    {
        public int MaGhe { get; set; }
        public int MaPhong { get; set; }
        public string TenGhe { get; set; } = string.Empty; // e.g., A1, B5...
        public string HangGhe { get; set; } = string.Empty; // A, B, C...
        public int SoCot { get; set; } // 1, 2, 3...
        public string LoaiGhe { get; set; } = "Thường"; // "Thường" (Standard), "VIP", "Đôi" (Couple)
        public decimal GiaPhuThu { get; set; } = 0;
        public string TrangThai { get; set; } = "Trống"; // "Trống" (Available), "Bảo trì" (Maintenance)

        public override string ToString()
        {
            return $"{TenGhe} ({LoaiGhe})";
        }
    }
}
