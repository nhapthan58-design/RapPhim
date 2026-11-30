using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    public class GheServiceTests
    {
        [Fact]
        public void SinhGhe_DungSoLuong()
        {
            // 8 hàng x 10 cột = 80 ghế
            var ghes = GheService.SinhDanhSachGhe(maPhong: 1, soHang: 8, soCot: 10);
            Assert.Equal(80, ghes.Count);
        }

        [Fact]
        public void SinhGhe_DungTenVaThuTu()
        {
            var ghes = GheService.SinhDanhSachGhe(maPhong: 1, soHang: 3, soCot: 4);
            Assert.Equal(12, ghes.Count);

            Assert.Equal("A1", ghes[0].TenGhe);
            Assert.Equal("A", ghes[0].HangGhe);
            Assert.Equal(1, ghes[0].SoCot);

            Assert.Equal("A4", ghes[3].TenGhe);
            Assert.Equal("B1", ghes[4].TenGhe);
            Assert.Equal("C4", ghes[11].TenGhe);
        }

        [Fact]
        public void SinhGhe_PhanLoaiVipVaDoi()
        {
            // Phòng 10 hàng x 10 cột: hàng 10 là ghế Đôi, các hàng giữa là VIP
            var ghes = GheService.SinhDanhSachGhe(maPhong: 1, soHang: 10, soCot: 10);

            var hangCuoi = ghes.Where(g => g.HangGhe == "J").ToList();
            Assert.All(hangCuoi, g => Assert.Equal("Đôi", g.LoaiGhe));
            Assert.All(hangCuoi, g => Assert.Equal(40000, g.GiaPhuThu));

            var gheA1 = ghes.First(g => g.TenGhe == "A1");
            Assert.Equal("Thường", gheA1.LoaiGhe);
            Assert.Equal(0, gheA1.GiaPhuThu);

            var gheE5 = ghes.First(g => g.TenGhe == "E5");
            Assert.Equal("VIP", gheE5.LoaiGhe);
            Assert.Equal(20000, gheE5.GiaPhuThu);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(27, 10)]
        [InlineData(8, 0)]
        [InlineData(8, 31)]
        public void SinhGhe_ThamSoKhongHopLe_NemNgoaiLe(int soHang, int soCot)
        {
            Assert.Throws<ArgumentException>(() => GheService.SinhDanhSachGhe(1, soHang, soCot));
        }
    }

    [Collection("Sequential")]
    public class PhimServiceTests : IDisposable
    {
        private readonly List<Phim> _backupPhim;
        private readonly List<LichChieu> _backupLich;

        public PhimServiceTests()
        {
            _backupPhim = DataManager.DanhSachPhim.ToList();
            _backupLich = DataManager.DanhSachLichChieu.ToList();
        }

        public void Dispose()
        {
            DataManager.DanhSachPhim.Clear();
            DataManager.DanhSachPhim.AddRange(_backupPhim);
            DataManager.DanhSachLichChieu.Clear();
            DataManager.DanhSachLichChieu.AddRange(_backupLich);
        }

        [Fact]
        public void ThemPhim_HopLe_ThanhCong()
        {
            int truoc = DataManager.DanhSachPhim.Count;
            var kq = PhimService.Them("Phim Test Mới", 120, "Hành động", "Đạo diễn A", DateTime.Today, "", "Mô tả", "Đang chiếu");

            Assert.True(kq.ThanhCong);
            Assert.Equal(truoc + 1, DataManager.DanhSachPhim.Count);

            var p = DataManager.DanhSachPhim.Last();
            Assert.Equal("Phim Test Mới", p.TenPhim);
            Assert.Equal(120, p.ThoiLuong);
        }

        [Theory]
        [InlineData("", 120)]
        [InlineData("   ", 120)]
        [InlineData("Phim A", 0)]
        [InlineData("Phim B", -10)]
        public void ThemPhim_KhongHopLe_TuChoi(string ten, int thoiLuong)
        {
            var kq = PhimService.Them(ten, thoiLuong, "Hành động", "", null, "", "", "");
            Assert.False(kq.ThanhCong);
        }

        [Fact]
        public void XoaPhim_CoLichChieu_BiTuChoi()
        {
            // Phim mã 1 đang có suất chiếu trong DataManager.DanhSachLichChieu
            if (!DataManager.DanhSachLichChieu.Any(l => l.MaPhim == 1))
            {
                DataManager.DanhSachLichChieu.Add(new LichChieu
                {
                    MaLichChieu = 9999,
                    MaPhim = 1,
                    MaPhong = 1,
                    GioBatDau = DateTime.Now.AddDays(2),
                    GioKetThuc = DateTime.Now.AddDays(2).AddHours(2)
                });
            }

            var kq = PhimService.Xoa(1);
            Assert.False(kq.ThanhCong);
            Assert.Contains("suất chiếu", kq.ThongBao);
        }

        [Fact]
        public void XoaPhim_KhongCoLichChieu_ThanhCong()
        {
            PhimService.Them("Phim Xóa Test", 90, "Hài", "", null, "", "", "");
            var p = DataManager.DanhSachPhim.Last();

            var kq = PhimService.Xoa(p.MaPhim);
            Assert.True(kq.ThanhCong);
            Assert.DoesNotContain(DataManager.DanhSachPhim, x => x.MaPhim == p.MaPhim);
        }
    }

    [Collection("Sequential")]
    public class PhongChieuServiceTests : IDisposable
    {
        private readonly List<PhongChieu> _backupPhong;
        private readonly List<Ghe> _backupGhe;
        private readonly List<LichChieu> _backupLich;

        public PhongChieuServiceTests()
        {
            _backupPhong = DataManager.DanhSachPhongChieu.ToList();
            _backupGhe = DataManager.DanhSachGhe.ToList();
            _backupLich = DataManager.DanhSachLichChieu.ToList();
        }

        public void Dispose()
        {
            DataManager.DanhSachPhongChieu.Clear();
            DataManager.DanhSachPhongChieu.AddRange(_backupPhong);
            DataManager.DanhSachGhe.Clear();
            DataManager.DanhSachGhe.AddRange(_backupGhe);
            DataManager.DanhSachLichChieu.Clear();
            DataManager.DanhSachLichChieu.AddRange(_backupLich);
        }

        [Fact]
        public void ThemPhong_TuDongSinhGhe_ThanhCong()
        {
            var kq = PhongChieuService.Them("Phòng Thử Nghiệm", "IMAX", 6, 8);
            Assert.True(kq.ThanhCong);

            var phongMoi = DataManager.DanhSachPhongChieu.Last();
            Assert.Equal("Phòng Thử Nghiệm", phongMoi.TenPhong);
            Assert.Equal(48, phongMoi.SoGhe);

            // Kiểm tra ghế tự động sinh trong DataManager.DanhSachGhe
            var ghes = DataManager.DanhSachGhe.Where(g => g.MaPhong == phongMoi.MaPhong).ToList();
            Assert.Equal(48, ghes.Count);
            Assert.Contains(ghes, g => g.TenGhe == "A1");
            Assert.Contains(ghes, g => g.TenGhe == "F8");
        }

        [Fact]
        public void XoaPhong_CoLichChieu_BiTuChoi()
        {
            if (!DataManager.DanhSachLichChieu.Any(l => l.MaPhong == 1))
            {
                DataManager.DanhSachLichChieu.Add(new LichChieu
                {
                    MaLichChieu = 9998,
                    MaPhim = 1,
                    MaPhong = 1,
                    GioBatDau = DateTime.Now.AddDays(2),
                    GioKetThuc = DateTime.Now.AddDays(2).AddHours(2)
                });
            }

            var kq = PhongChieuService.Xoa(1);
            Assert.False(kq.ThanhCong);
            Assert.Contains("suất chiếu", kq.ThongBao);
        }

        [Fact]
        public void XoaPhong_KhongCoLichChieu_XoaCaPhongVaGhe()
        {
            PhongChieuService.Them("Phòng Xóa Test", "2D", 5, 5);
            var phong = DataManager.DanhSachPhongChieu.Last();
            int maPhong = phong.MaPhong;

            Assert.Contains(DataManager.DanhSachGhe, g => g.MaPhong == maPhong);

            var kq = PhongChieuService.Xoa(maPhong);
            Assert.True(kq.ThanhCong);
            Assert.DoesNotContain(DataManager.DanhSachPhongChieu, p => p.MaPhong == maPhong);
            Assert.DoesNotContain(DataManager.DanhSachGhe, g => g.MaPhong == maPhong);
        }
    }
}
