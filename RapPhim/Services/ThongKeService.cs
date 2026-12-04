using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services;

public static class ThongKeService
{
    public static IThongKeRepository TaoRepository()
    {
        return CauHinhLuuTru.TaoThongKeRepository();
    }

    public static BaoCaoThongKe LayBaoCao(DateTime tuNgay, DateTime denNgay) => TaoRepository().LayBaoCao(tuNgay, denNgay);
}
