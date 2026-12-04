namespace RapPhim.Models;

public sealed record DoanhThuTheoNgay(DateTime Ngay, int SoVe, int SoHoaDon, decimal DoanhThu);
public sealed record DoanhThuTheoPhim(int MaPhim, string TenPhim, int SoVe, decimal DoanhThu);
public sealed record TongQuanThongKe(int SoVe, int SoHoaDon, decimal DoanhThu, string PhimDauBang);
public sealed record BaoCaoThongKe(DateTime TuNgay, DateTime DenNgay, TongQuanThongKe TongQuan,
    IReadOnlyList<DoanhThuTheoNgay> TheoNgay, IReadOnlyList<DoanhThuTheoPhim> TheoPhim);
