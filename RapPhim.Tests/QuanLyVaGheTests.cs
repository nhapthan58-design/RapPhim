using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    internal sealed class InMemoryRepository<T> : IRepository<T>
    {
        private readonly List<T> _items = new();

        public bool HasData() => _items.Count > 0;
        public List<T> LoadAll() => _items.ToList();
        public void SaveAll(IEnumerable<T> items)
        {
            _items.Clear();
            _items.AddRange(items);
        }
    }

    public class GheServiceTests
    {
        [Fact]
        public void GenerateSeats_ExactCount()
        {
            // 8 rows x 10 columns = 80 seats
            var ghes = GheService.SinhDanhSachGhe(maPhong: 1, soHang: 8, soCot: 10);
            Assert.Equal(80, ghes.Count);
        }

        [Fact]
        public void GenerateSeats_ProperNamesAndOrder()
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
        public void GenerateSeats_AssignsVipAndCoupleTiers()
        {
            // 10-row x 10-col room: row 10 (J) is Couple, middle rows are VIP
            var ghes = GheService.SinhDanhSachGhe(maPhong: 1, soHang: 10, soCot: 10);

            var lastRow = ghes.Where(g => g.HangGhe == "J").ToList();
            Assert.All(lastRow, g => Assert.Equal("Đôi", g.LoaiGhe));
            Assert.All(lastRow, g => Assert.Equal(40000, g.GiaPhuThu));

            var seatA1 = ghes.First(g => g.TenGhe == "A1");
            Assert.Equal("Thường", seatA1.LoaiGhe);
            Assert.Equal(0, seatA1.GiaPhuThu);

            var seatE5 = ghes.First(g => g.TenGhe == "E5");
            Assert.Equal("VIP", seatE5.LoaiGhe);
            Assert.Equal(20000, seatE5.GiaPhuThu);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(27, 10)]
        [InlineData(8, 0)]
        [InlineData(8, 31)]
        public void GenerateSeats_InvalidDimensions_Throws(int soHang, int soCot)
        {
            Assert.Throws<ArgumentException>(() => GheService.SinhDanhSachGhe(1, soHang, soCot));
        }
    }

    [Collection("Sequential")]
    public class GheStatusUpdateTests : IDisposable
    {
        private readonly IRepository<Ghe> _prevGheRepo;

        public GheStatusUpdateTests()
        {
            _prevGheRepo = DataManager.GheRepo;
            DataManager.GheRepo = new InMemoryRepository<Ghe>();
        }

        public void Dispose()
        {
            DataManager.GheRepo = _prevGheRepo;
        }

        [Fact]
        public void UpdateSeatStatus_TogglesBetweenAvailableAndMaintenance()
        {
            var ghe = new Ghe { MaGhe = 1, MaPhong = 1, TenGhe = "A1", TrangThai = "Trống" };
            var res1 = GheService.CapNhatTrangThaiGhe(ghe, "Maintenance");
            Assert.True(res1.ThanhCong);
            Assert.Equal("Bảo trì", ghe.TrangThai);

            var res2 = GheService.CapNhatTrangThaiGhe(ghe, "Available");
            Assert.True(res2.ThanhCong);
            Assert.Equal("Trống", ghe.TrangThai);

            var res3 = GheService.CapNhatTrangThaiGhe(ghe, "InvalidStatus");
            Assert.False(res3.ThanhCong);
            Assert.Equal("Trống", ghe.TrangThai);
        }
    }

    [Collection("Sequential")]
    public class PhimServiceTests : IDisposable
    {
        private readonly IRepository<Phim> _prevPhimRepo;
        private readonly IRepository<PhongChieu> _prevPhongRepo;
        private readonly IRepository<Ghe> _prevGheRepo;
        private readonly ILichChieuRepository _prevLichRepo;
        private readonly IDanhMucProvider _prevCatalog;
        private readonly List<Phim> _backupPhim;
        private readonly List<LichChieu> _backupLich;

        public PhimServiceTests()
        {
            _prevPhimRepo = DataManager.PhimRepo;
            _prevPhongRepo = DataManager.PhongChieuRepo;
            _prevGheRepo = DataManager.GheRepo;
            _prevLichRepo = DataManager.Repository;
            _prevCatalog = DataManager.DanhMucProvider;

            DataManager.PhimRepo = new InMemoryRepository<Phim>();
            DataManager.PhongChieuRepo = new InMemoryRepository<PhongChieu>();
            DataManager.GheRepo = new InMemoryRepository<Ghe>();
            DataManager.DungDanhMucProvider(new MauDanhMucProvider());
            DataManager.DungRepository(new InMemoryLichChieuRepository());

            _backupPhim = DataManager.DanhSachPhim.ToList();
            _backupLich = DataManager.DanhSachLichChieu.ToList();
        }

        public void Dispose()
        {
            DataManager.DanhSachPhim.Clear();
            DataManager.DanhSachPhim.AddRange(_backupPhim);
            DataManager.DanhSachLichChieu.Clear();
            DataManager.DanhSachLichChieu.AddRange(_backupLich);

            DataManager.PhimRepo = _prevPhimRepo;
            DataManager.PhongChieuRepo = _prevPhongRepo;
            DataManager.GheRepo = _prevGheRepo;
            DataManager.DungDanhMucProvider(_prevCatalog);
            DataManager.DungRepository(_prevLichRepo);
        }

        [Fact]
        public void AddMovie_Valid_Succeeds()
        {
            int before = DataManager.DanhSachPhim.Count;
            var kq = PhimService.Them("Test Movie", 120, "Action", "Director A", DateTime.Today, "", "Synopsis", "Now Showing");

            Assert.True(kq.ThanhCong);
            Assert.Equal(before + 1, DataManager.DanhSachPhim.Count);

            var p = DataManager.DanhSachPhim.Last();
            Assert.Equal("Test Movie", p.TenPhim);
            Assert.Equal(120, p.ThoiLuong);
        }

        [Theory]
        [InlineData("", 120)]
        [InlineData("   ", 120)]
        [InlineData("Movie A", 0)]
        [InlineData("Movie B", -10)]
        public void AddMovie_Invalid_IsRejected(string ten, int thoiLuong)
        {
            var kq = PhimService.Them(ten, thoiLuong, "Action", "", null, "", "", "");
            Assert.False(kq.ThanhCong);
        }

        [Fact]
        public void DeleteMovie_WithShowtimes_IsRejected()
        {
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
            Assert.Contains("showtime", kq.ThongBao, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void DeleteMovie_WithoutShowtimes_Succeeds()
        {
            PhimService.Them("Deletable Movie", 90, "Comedy", "", null, "", "", "");
            var p = DataManager.DanhSachPhim.Last();

            var kq = PhimService.Xoa(p.MaPhim);
            Assert.True(kq.ThanhCong);
            Assert.DoesNotContain(DataManager.DanhSachPhim, x => x.MaPhim == p.MaPhim);
        }

        [Fact]
        public void ResolvePosterPath_FindsBundledPoster_AndReturnsNullForMissing()
        {
            string? resolved = PhimService.TimDuongDanPoster("inside_out_2.jpg");
            Assert.NotNull(resolved);
            Assert.True(File.Exists(resolved));

            Assert.Null(PhimService.TimDuongDanPoster(null));
            Assert.Null(PhimService.TimDuongDanPoster("   "));
            Assert.Null(PhimService.TimDuongDanPoster("khong_ton_tai_999.jpg"));
        }
    }

    [Collection("Sequential")]
    public class PhongChieuServiceTests : IDisposable
    {
        private readonly IRepository<Phim> _prevPhimRepo;
        private readonly IRepository<PhongChieu> _prevPhongRepo;
        private readonly IRepository<Ghe> _prevGheRepo;
        private readonly ILichChieuRepository _prevLichRepo;
        private readonly IDanhMucProvider _prevCatalog;
        private readonly IVeDaBanProvider _prevVeDaBan;
        private readonly List<PhongChieu> _backupPhong;
        private readonly List<Ghe> _backupGhe;
        private readonly List<LichChieu> _backupLich;

        public PhongChieuServiceTests()
        {
            _prevPhimRepo = DataManager.PhimRepo;
            _prevPhongRepo = DataManager.PhongChieuRepo;
            _prevGheRepo = DataManager.GheRepo;
            _prevLichRepo = DataManager.Repository;
            _prevCatalog = DataManager.DanhMucProvider;
            _prevVeDaBan = DataManager.VeDaBanProvider;

            DataManager.PhimRepo = new InMemoryRepository<Phim>();
            DataManager.PhongChieuRepo = new InMemoryRepository<PhongChieu>();
            DataManager.GheRepo = new InMemoryRepository<Ghe>();
            DataManager.DungDanhMucProvider(new MauDanhMucProvider());
            DataManager.DungRepository(new InMemoryLichChieuRepository());
            DataManager.DungVeDaBanProvider(new BoDemVeDaBanProvider());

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

            DataManager.PhimRepo = _prevPhimRepo;
            DataManager.PhongChieuRepo = _prevPhongRepo;
            DataManager.GheRepo = _prevGheRepo;
            DataManager.DungDanhMucProvider(_prevCatalog);
            DataManager.DungRepository(_prevLichRepo);
            DataManager.DungVeDaBanProvider(_prevVeDaBan);
        }

        [Fact]
        public void AddRoom_AutoGeneratesSeats_Succeeds()
        {
            var kq = PhongChieuService.Them("Test Room", "IMAX", 6, 8);
            Assert.True(kq.ThanhCong);

            var phongMoi = DataManager.DanhSachPhongChieu.Last();
            Assert.Equal("Test Room", phongMoi.TenPhong);
            Assert.Equal(48, phongMoi.SoGhe);

            var ghes = DataManager.DanhSachGhe.Where(g => g.MaPhong == phongMoi.MaPhong).ToList();
            Assert.Equal(48, ghes.Count);
            Assert.Contains(ghes, g => g.TenGhe == "A1");
            Assert.Contains(ghes, g => g.TenGhe == "F8");
        }

        [Fact]
        public void DeleteRoom_WithShowtimes_IsRejected()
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
            Assert.Contains("showtime", kq.ThongBao, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void DeleteRoom_WithoutShowtimes_DeletesRoomAndSeats()
        {
            PhongChieuService.Them("Deletable Room", "2D", 5, 5);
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
