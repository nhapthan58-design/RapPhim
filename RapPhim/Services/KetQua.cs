using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Result of an operation (scheduling, movie, room, seat, etc.).
    /// </summary>
    public record KetQua(bool ThanhCong, string ThongBao, LichChieu? LichXungDot = null)
    {
        public static KetQua Ok(string thongBao = "") => new(true, thongBao);
        public static KetQua Loi(string thongBao, LichChieu? xungDot = null) => new(false, thongBao, xungDot);
        public static KetQua ThanhCongKq(string thongBao) => new(true, thongBao);
        public static KetQua ThatBai(string thongBao) => new(false, thongBao);
    }
}
