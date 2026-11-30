namespace RapPhim.Models
{
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public int MaNhanVien { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public decimal TongTien { get; set; }
        public string PhuongThucTT { get; set; } = "Tiền mặt";
        public string GhiChu { get; set; } = string.Empty;
    }
}
