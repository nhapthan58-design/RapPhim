using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Data
{
    public static class DataManager
    {
        private static ILichChieuRepository? _repo;
        private static IDanhMucProvider? _danhMucProvider;
        private static IVeDaBanProvider? _veDaBanProvider;
        private static ITicketSalesRepository? _ticketSalesRepository;

        public static IRepository<Phim> PhimRepo { get; set; } = new JsonPhimRepository();
        public static IRepository<PhongChieu> PhongChieuRepo { get; set; } = new JsonPhongChieuRepository();
        public static IRepository<Ghe> GheRepo { get; set; } = CauHinhLuuTru.TaoGheRepository();

        private static readonly List<Phim> _danhSachPhim = new();
        private static readonly List<PhongChieu> _danhSachPhongChieu = new();
        private static readonly List<Ghe> _danhSachGhe = new();
        private static readonly List<LichChieu> _danhSachLichChieu = new();

        private static bool _daTaiDanhMuc = false;
        private static bool _daTaiGhe = false;
        private static bool _daTaiLichChieu = false;
        private static bool _choPhepTaoMau = true;

        public static string? LoiTaiLanCuoi { get; private set; }

        public static ILichChieuRepository Repository => _repo ??= CauHinhLuuTru.TaoRepository();

        public static IDanhMucProvider DanhMucProvider => _danhMucProvider ??= CauHinhLuuTru.TaoDanhMucProvider();

        public static IVeDaBanProvider VeDaBanProvider => _veDaBanProvider ??= CauHinhLuuTru.CreateSoldTicketCounterProvider();
        public static ITicketSalesRepository TicketSalesRepository => _ticketSalesRepository ??= CauHinhLuuTru.CreateTicketSalesRepository();

        public static void DungRepository(ILichChieuRepository repo, bool choPhepTaoMau = false)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _danhSachLichChieu.Clear();
            _daTaiLichChieu = false;
            _choPhepTaoMau = choPhepTaoMau;
        }

        public static void DungDanhMucProvider(IDanhMucProvider provider)
        {
            _danhMucProvider = provider ?? throw new ArgumentNullException(nameof(provider));
            _danhSachPhim.Clear();
            _danhSachPhongChieu.Clear();
            _daTaiDanhMuc = false;
        }

        public static void DungVeDaBanProvider(IVeDaBanProvider provider)
        {
            _veDaBanProvider = provider ?? throw new ArgumentNullException(nameof(provider));
        }

        public static void UseTicketSalesRepository(ITicketSalesRepository repository)
        {
            _ticketSalesRepository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public static List<Phim> DanhSachPhim
        {
            get
            {
                if (!_daTaiDanhMuc) TaiDanhMuc();
                return _danhSachPhim;
            }
        }

        public static List<PhongChieu> DanhSachPhongChieu
        {
            get
            {
                if (!_daTaiDanhMuc) TaiDanhMuc();
                return _danhSachPhongChieu;
            }
        }

        public static List<Ghe> DanhSachGhe
        {
            get
            {
                if (!_daTaiGhe) TaiGhe();
                return _danhSachGhe;
            }
        }

        public static List<LichChieu> DanhSachLichChieu
        {
            get
            {
                if (!_daTaiLichChieu) TaiLai();
                return _danhSachLichChieu;
            }
        }


        private static void TaiDanhMuc()
        {
            try
            {
                var provider = DanhMucProvider;
                if (provider is MauDanhMucProvider)
                {
                    var phim = PhimRepo.HasData() ? PhimRepo.LoadAll() : new List<Phim>();
                    if (phim.Count == 0)
                    {
                        phim = provider.LayDanhSachPhim().ToList();
                        PhimRepo.SaveAll(phim);
                    }

                    var phong = PhongChieuRepo.HasData() ? PhongChieuRepo.LoadAll() : new List<PhongChieu>();
                    if (phong.Count == 0)
                    {
                        phong = provider.LayDanhSachPhong().ToList();
                        PhongChieuRepo.SaveAll(phong);
                    }

                    _danhSachPhim.Clear();
                    _danhSachPhim.AddRange(phim);
                    _danhSachPhongChieu.Clear();
                    _danhSachPhongChieu.AddRange(phong);
                }
                else
                {
                    var phim = provider.LayDanhSachPhim().ToList();
                    var phong = provider.LayDanhSachPhong().ToList();

                    _danhSachPhim.Clear();
                    _danhSachPhim.AddRange(phim);
                    _danhSachPhongChieu.Clear();
                    _danhSachPhongChieu.AddRange(phong);
                }
            }
            catch (Exception ex)
            {
                LoiTaiLanCuoi = "Cannot load movies/rooms: " + ex.Message;
            }
            _daTaiDanhMuc = true;
        }

        public static void TaiLaiGhe()
        {
            LoiTaiLanCuoi = null;
            _daTaiGhe = false;
            _danhSachGhe.Clear();
            TaiGhe();
        }

        private static void TaiGhe()
        {
            if (!_daTaiDanhMuc) TaiDanhMuc();

            try
            {
                if (GheRepo.HasData())
                {
                    var loaded = GheRepo.LoadAll();
                    if (loaded.Count > 0)
                    {
                        _danhSachGhe.Clear();
                        _danhSachGhe.AddRange(loaded);
                        _daTaiGhe = true;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                if (CauHinhLuuTru.DangDungSql)
                {
                    _danhSachGhe.Clear();
                    LoiTaiLanCuoi = "Cannot load seats from SQL Server: " + ex.Message;
                    _daTaiGhe = true;
                    return;
                }
            }

            _danhSachGhe.Clear();
            int currentMaGhe = 1;
            foreach (var phong in _danhSachPhongChieu)
            {
                int soHang = phong.SoHang > 0 ? phong.SoHang : 8;
                int soCot = phong.SoCot > 0 ? phong.SoCot : 10;
                var ghes = GheService.SinhDanhSachGhe(phong.MaPhong, soHang, soCot, currentMaGhe);
                _danhSachGhe.AddRange(ghes);
                currentMaGhe += ghes.Count;
            }
            LuuGhe();
            _daTaiGhe = true;
        }

        public static void TaiLai()
        {
            LoiTaiLanCuoi = null;
            TaiDanhMuc();

            var repo = Repository;
            if (!_daTaiLichChieu && _choPhepTaoMau && !repo.HasData())
            {
                _daTaiLichChieu = true;
                TaoDuLieuMau();
                return;
            }

            try
            {
                var loaded = repo.LoadAll();
                _danhSachLichChieu.Clear();
                _danhSachLichChieu.AddRange(loaded);
                DongBoTenTuPhimPhong();
            }
            catch (Exception ex)
            {
                LoiTaiLanCuoi = "Cannot load showtimes: " + ex.Message;
            }
            _daTaiLichChieu = true;
        }

        public static void DongBoTenTuPhimPhong()
        {
            foreach (var l in _danhSachLichChieu)
            {
                var phim = _danhSachPhim.FirstOrDefault(p => p.MaPhim == l.MaPhim);
                var phong = _danhSachPhongChieu.FirstOrDefault(p => p.MaPhong == l.MaPhong);
                if (phim != null) l.TenPhim = phim.TenPhim;
                if (phong != null) l.TenPhong = phong.TenPhong;
            }
        }


        public static bool Luu()
        {
            try
            {
                foreach (var l in _danhSachLichChieu)
                {
                    Repository.Update(l);
                }
                return true;
            }
            catch { return false; }
        }

        public static bool LuuPhim()
        {
            try
            {
                PhimRepo.SaveAll(DanhSachPhim);
                return true;
            }
            catch { return false; }
        }

        public static bool LuuPhongChieu()
        {
            try
            {
                PhongChieuRepo.SaveAll(DanhSachPhongChieu);
                return true;
            }
            catch { return false; }
        }

        public static bool LuuGhe()
        {
            try
            {
                GheRepo.SaveAll(_danhSachGhe);
                return true;
            }
            catch { return false; }
        }


        public static LichChieu? KiemTraTrungGio(int maPhong, DateTime gioBatDau, DateTime gioKetThuc, int maLichChieuHienTai = -1)
            => LichChieuService.TimXungDot(DanhSachLichChieu, maPhong, gioBatDau, gioKetThuc, maLichChieuHienTai);

        public static (bool Success, string Message, LichChieu? Conflict) ThemLichChieu(int maPhim, int maPhong, DateTime gioBatDau)
        {
            var kq = LichChieuService.Them(maPhim, maPhong, gioBatDau);
            return (kq.ThanhCong, kq.ThongBao, kq.LichXungDot);
        }

        public static (bool Success, string Message) CapNhatLichChieu(int maLichChieu, int maPhim, int maPhong, DateTime gioBatDau)
        {
            var kq = LichChieuService.CapNhat(maLichChieu, maPhim, maPhong, gioBatDau);
            return (kq.ThanhCong, kq.ThongBao);
        }

        public static (bool Success, string Message) XoaLichChieu(int maLichChieu)
        {
            var kq = LichChieuService.Xoa(maLichChieu);
            return (kq.ThanhCong, kq.ThongBao);
        }


        public static void TaoDuLieuMau()
        {
            if (Repository.HasData())
            {
                TaiLai();
                return;
            }

            if (!_daTaiDanhMuc) TaiDanhMuc();

            var ngay = DateTime.Today.AddDays(1);
            (int phim, int phong, int gio, int ve)[] mau =
            {
                (1, 1, 9, 25),   // One showtime already has tickets sold (locked: cannot edit/delete)
                (2, 1, 13, 0),
                (3, 2, 10, 0),
                (4, 3, 14, 0),
                (5, 2, 15, 0)
            };

            try
            {
                foreach (var (maPhim, maPhong, gio, ve) in mau)
                {
                    var phim = _danhSachPhim.FirstOrDefault(p => p.MaPhim == maPhim);
                    var phong = _danhSachPhongChieu.FirstOrDefault(p => p.MaPhong == maPhong);
                    if (phim == null || phong == null) continue;

                    var bd = ngay.AddHours(gio);
                    Repository.Insert(new LichChieu
                    {
                        MaPhim = maPhim,
                        MaPhong = maPhong,
                        GioBatDau = bd,
                        GioKetThuc = bd.AddMinutes(phim.ThoiLuong),
                        SoVeDaBan = ve,
                        TenPhim = phim.TenPhim,
                        TenPhong = phong.TenPhong,
                        ThoiLuongPhim = phim.ThoiLuong
                    });
                }
            }
            catch (Exception)
            {
            }

            TaiLai();
        }
    }
}
