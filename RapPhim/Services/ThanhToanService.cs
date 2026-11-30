using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    public sealed record KetQuaThanhToan(bool ThanhCong, string ThongBao, BanVeHoaDon? GiaoDich = null);

    public static class ThanhToanService
    {
        private static readonly string[] PhuongThucHopLe = { "Ti\u1ec1n m\u1eb7t", "Chuy\u1ec3n kho\u1ea3n", "Th\u1ebb" };

        public static IReadOnlyList<Ve> LayVeDaBan(int maLichChieu) => DataManager.BanVeRepository.LayVeDaBan(maLichChieu);

        public static decimal TinhDonGia(int maLichChieu, Ghe ghe) => DataManager.BanVeRepository.LayGiaGoc(maLichChieu) + ghe.GiaPhuThu;

        public static KetQuaThanhToan ThanhToan(int maLichChieu, int maNhanVien, IReadOnlyCollection<Ghe> danhSachGhe, string phuongThucTT)
        {
            if (danhSachGhe == null || danhSachGhe.Count == 0) return new(false, "Ch\u01b0a ch\u1ecdn gh\u1ebf.");
            if (maNhanVien <= 0) return new(false, "M\u00e3 nh\u00e2n vi\u00ean kh\u00f4ng h\u1ee3p l\u1ec7.");
            if (!PhuongThucHopLe.Contains(phuongThucTT, StringComparer.Ordinal)) return new(false, "Ph\u01b0\u01a1ng th\u1ee9c thanh to\u00e1n kh\u00f4ng h\u1ee3p l\u1ec7.");
            if (danhSachGhe.Any(g => g == null || g.MaGhe <= 0) || danhSachGhe.Select(g => g.MaGhe).Distinct().Count() != danhSachGhe.Count)
                return new(false, "Danh s\u00e1ch gh\u1ebf kh\u00f4ng h\u1ee3p l\u1ec7.");

            DataManager.TaiLai();
            var lich = DataManager.DanhSachLichChieu.FirstOrDefault(x => x.MaLichChieu == maLichChieu);
            if (lich == null) return new(false, "Kh\u00f4ng t\u00ecm th\u1ea5y su\u1ea5t chi\u1ebfu.");
            if (lich.GioBatDau <= DateTime.Now) return new(false, "Su\u1ea5t chi\u1ebfu \u0111\u00e3 b\u1eaft \u0111\u1ea7u.");
            if (danhSachGhe.Any(g => g.MaPhong != lich.MaPhong || g.TrangThai != "Tr\u1ed1ng")) return new(false, "Gh\u1ebf kh\u00f4ng thu\u1ed9c ph\u00f2ng ho\u1eb7c kh\u00f4ng kh\u1ea3 d\u1ee5ng.");

            try
            {
                var sold = LayVeDaBan(maLichChieu).Select(v => v.MaGhe).ToHashSet();
                var duplicate = danhSachGhe.FirstOrDefault(g => sold.Contains(g.MaGhe));
                if (duplicate != null) return new(false, $"Gh\u1ebf {duplicate.TenGhe} \u0111\u00e3 \u0111\u01b0\u1ee3c b\u00e1n.");
            }
            catch (Exception ex) { return new(false, "Kh\u00f4ng \u0111\u1ecdc \u0111\u01b0\u1ee3c tr\u1ea1ng th\u00e1i gh\u1ebf: " + ex.Message); }

            var ve = danhSachGhe.Select(g => new Ve { MaLichChieu = maLichChieu, MaGhe = g.MaGhe, GiaVe = TinhDonGia(maLichChieu, g), TrangThai = "\u0110\u00e3 b\u00e1n" }).ToList();
            var hoaDon = new HoaDon { MaNhanVien = maNhanVien, NgayLap = DateTime.Now, TongTien = ve.Sum(v => v.GiaVe), PhuongThucTT = phuongThucTT };
            bool daGhiSoVe = false;
            try
            {
                var repo = DataManager.BanVeRepository;
                if (!repo.CapNhatSoVeTrongGiaoDich)
                {
                    var kq = LichChieuService.GhiNhanBanVe(maLichChieu, ve.Count);
                    if (!kq.ThanhCong) return new(false, kq.ThongBao);
                    daGhiSoVe = true;
                }
                var saved = repo.TaoHoaDon(hoaDon, ve);
                DataManager.TaiLai();
                return new(true, "Thanh to\u00e1n th\u00e0nh c\u00f4ng.", saved);
            }
            catch (Exception ex)
            {
                if (daGhiSoVe) LichChieuService.HuyVe(maLichChieu, ve.Count);
                return new(false, "Thanh to\u00e1n kh\u00f4ng th\u00e0nh c\u00f4ng: " + ex.Message);
            }
        }
    }
}
