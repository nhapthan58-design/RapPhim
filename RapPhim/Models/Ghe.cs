namespace RapPhim.Models
{
    public class Ghe
    {
        public int MaGhe { get; set; }
        public int MaPhong { get; set; }
        public string TenGhe { get; set; } = string.Empty; // Ví dụ: A1, B5...
        public string HangGhe { get; set; } = string.Empty; // A, B, C...
        public int SoCot { get; set; } // 1, 2, 3...
        public string LoaiGhe { get; set; } = "Thường"; // "Thường", "VIP", "Đôi"
        public decimal GiaPhuThu { get; set; } = 0;
        public string TrangThai { get; set; } = "Trống"; // "Trống", "Bảo trì"

        public override string ToString()
        {
            return $"{TenGhe} ({LoaiGhe})";
        }
    }
}
