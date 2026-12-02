namespace RapPhim.Models
{
    public class Phim
    {
        public int MaPhim { get; set; }
        public string TenPhim { get; set; } = string.Empty;
        public int ThoiLuong { get; set; } // Duration in minutes
        public string TheLoai { get; set; } = string.Empty;
        public string DaoDien { get; set; } = string.Empty;
        public DateTime? NgayKhoiChieu { get; set; }
        public string PosterPath { get; set; } = string.Empty; // Poster filename or full path
        public string MoTa { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Now Showing"; // "Now Showing", "Coming Soon", "Stopped"

        public override string ToString()
        {
            return $"{TenPhim} ({ThoiLuong} min)";
        }
    }
}
