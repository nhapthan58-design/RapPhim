namespace RapPhim.Models
{
    public class Ve
    {
        public int MaVe { get; set; }
        public int MaHoaDon { get; set; }
        public int MaLichChieu { get; set; }
        public int MaGhe { get; set; }
        public decimal GiaVe { get; set; }
        public DateTime NgayBan { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = "Đã bán"; // "Đã bán" (Sold), "Đã hủy" (Cancelled)
    }
}
