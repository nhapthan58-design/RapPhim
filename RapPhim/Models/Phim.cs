namespace RapPhim.Models
{
    public class Phim
    {
        public int MaPhim { get; set; }
        public string TenPhim { get; set; } = string.Empty;
        public int ThoiLuong { get; set; } // Thời lượng tính bằng phút
        public string TheLoai { get; set; } = string.Empty;
        public string DaoDien { get; set; } = string.Empty;
        public DateTime? NgayKhoiChieu { get; set; }
        public string PosterPath { get; set; } = string.Empty; // Tên file hoặc đường dẫn ảnh poster
        public string MoTa { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Đang chiếu"; // "Đang chiếu", "Sắp chiếu", "Ngừng chiếu"

        public override string ToString()
        {
            return $"{TenPhim} ({ThoiLuong} min)";
        }
    }
}
