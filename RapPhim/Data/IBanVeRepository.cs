using RapPhim.Models;

namespace RapPhim.Data
{
    public interface IBanVeRepository
    {
        bool CapNhatSoVeTrongGiaoDich { get; }
        decimal LayGiaGoc(int maLichChieu);
        IReadOnlyList<Ve> LayVeDaBan(int maLichChieu);
        BanVeHoaDon TaoHoaDon(HoaDon hoaDon, IReadOnlyList<Ve> ve);
    }
}
