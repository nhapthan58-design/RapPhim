using RapPhim.Models;

namespace RapPhim.Data;

public interface IThongKeRepository
{
    BaoCaoThongKe LayBaoCao(DateTime tuNgay, DateTime denNgay);
}
