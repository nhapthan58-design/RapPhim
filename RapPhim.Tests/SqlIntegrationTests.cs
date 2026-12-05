using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    /// <summary>Wraps a real repository and lets a test inject "another machine saved first" just before Insert.</summary>
    internal class RacingRepository : ILichChieuRepository
    {
        private readonly ILichChieuRepository _inner;
        public Action? TruocKhiInsert { get; set; }

        public RacingRepository(ILichChieuRepository inner) => _inner = inner;

        public bool HasData() => _inner.HasData();
        public List<LichChieu> LoadAll() => _inner.LoadAll();
        public LichChieu Insert(LichChieu item)
        {
            TruocKhiInsert?.Invoke();
            return _inner.Insert(item);
        }
        public void Update(LichChieu item) => _inner.Update(item);
        public void Delete(int maLichChieu) => _inner.Delete(maLichChieu);
    }

    /// <summary>Scheduling service running on top of the real SQL repository + SQL catalog.</summary>
    [Collection("Sequential")]
    public class SqlServiceIntegrationTests : IDisposable
    {
        private static int _dayCounter;
        private readonly SqlTestDatabase _db;
        private readonly ILichChieuRepository _prevRepo;
        private readonly IDanhMucProvider _prevCatalog;
        private readonly Func<DateTime> _prevNow;
        private readonly DateTime _today;

        public SqlServiceIntegrationTests(SqlTestDatabase db)
        {
            _db = db;
            _prevRepo = DataManager.Repository;
            _prevCatalog = DataManager.DanhMucProvider;
            _prevNow = LichChieuService.Now;

            _today = new DateTime(2033, 1, 1).AddDays(Interlocked.Increment(ref _dayCounter));
            LichChieuService.Now = () => _today.AddHours(6);

            if (db.Available)
            {
                DataManager.DungRepository(new SqlLichChieuRepository(db.ConnectionString));
                DataManager.DungDanhMucProvider(new SqlDanhMucProvider(db.ConnectionString));
            }
        }

        public void Dispose()
        {
            LichChieuService.Now = _prevNow;
            DataManager.DungDanhMucProvider(_prevCatalog);
            DataManager.DungRepository(_prevRepo);
        }

        [SqlFact]
        public void Catalog_ComesFromSqlTables()
        {
            Assert.Equal(20, DataManager.DanhSachPhim.Count);
            Assert.Equal(5, DataManager.DanhSachPhongChieu.Count);

            var movie1 = DataManager.DanhSachPhim.First(p => p.MaPhim == 1);
            Assert.Equal("avengers_endgame.jpg", movie1.PosterPath);
            Assert.Equal("Now Showing", movie1.TrangThai);

            var room1 = DataManager.DanhSachPhongChieu.First(p => p.MaPhong == 1);
            Assert.Equal(120, room1.SoGhe);
            Assert.Equal(10, room1.SoHang);
            Assert.Equal(12, room1.SoCot);
            Assert.Equal("2D", room1.LoaiPhong);
            Assert.Equal("Hoạt động", room1.TrangThai);

            var room3 = DataManager.DanhSachPhongChieu.First(p => p.MaPhong == 3);
            Assert.Equal(200, room3.SoGhe);
            Assert.Equal(10, room3.SoHang);
            Assert.Equal(20, room3.SoCot);
            Assert.Equal("IMAX", room3.LoaiPhong);
        }

        [SqlFact]
        public void Them_SavesToDatabase_ThenRejectsOverlap()
        {
            var ok = LichChieuService.Them(1, 1, _today.AddHours(10));
            Assert.True(ok.ThanhCong, ok.ThongBao);
            Assert.Contains(new SqlLichChieuRepository(_db.ConnectionString).LoadAll(),
                l => l.MaPhong == 1 && l.GioBatDau == _today.AddHours(10));

            var overlap = LichChieuService.Them(2, 1, _today.AddHours(11));
            Assert.False(overlap.ThanhCong);
            Assert.NotNull(overlap.LichXungDot);
        }

        [SqlFact]
        public void Them_WhenAnotherMachineSavesFirst_ReturnsConflict_NotCrash()
        {
            var real = new SqlLichChieuRepository(_db.ConnectionString);
            var racing = new RacingRepository(real)
            {
                // Another machine grabs the same slot after our own check passed, right before our save.
                TruocKhiInsert = () => real.Insert(new LichChieu
                {
                    MaPhim = 3, MaPhong = 2,
                    GioBatDau = _today.AddHours(14), GioKetThuc = _today.AddHours(14).AddMinutes(131)
                })
            };
            DataManager.DungRepository(racing);

            var kq = LichChieuService.Them(1, 2, _today.AddHours(15));
            Assert.False(kq.ThanhCong);
            Assert.NotNull(kq.LichXungDot);
            Assert.Contains("TIME CONFLICT", kq.ThongBao);
            Assert.Equal(1, real.LoadAll().Count(l => l.MaPhong == 2 && l.GioBatDau.Date == _today));
        }

        [SqlFact]
        public void CapNhat_AndXoa_WorkAgainstDatabase()
        {
            Assert.True(LichChieuService.Them(1, 3, _today.AddHours(10)).ThanhCong);
            var l = DataManager.DanhSachLichChieu.First(x => x.MaPhong == 3 && x.GioBatDau.Date == _today);

            var upd = LichChieuService.CapNhat(l.MaLichChieu, 1, 3, _today.AddHours(12));
            Assert.True(upd.ThanhCong, upd.ThongBao);

            var del = LichChieuService.Xoa(l.MaLichChieu);
            Assert.True(del.ThanhCong, del.ThongBao);
            Assert.DoesNotContain(DataManager.DanhSachLichChieu, x => x.MaLichChieu == l.MaLichChieu);
        }

        [SqlFact]
        public void SeededShowtimeWithTickets_IsLocked()
        {
            DataManager.TaiLai();
            var seeded = DataManager.DanhSachLichChieu.First(x => x.MaLichChieu == 1);
            Assert.False(LichChieuService.CoTheSuaXoa(seeded, new DateTime(2000, 1, 1), out string lyDo));
            Assert.Contains("sold", lyDo, StringComparison.OrdinalIgnoreCase);

            var del = LichChieuService.Xoa(1);
            Assert.False(del.ThanhCong);
        }

        [SqlFact]
        public void UnreachableDatabase_IsReportedNotSwallowed()
        {
            const string bad = "Server=127.0.0.1,1;Database=QLRapPhim;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;";
            DataManager.DungRepository(new SqlLichChieuRepository(bad));
            DataManager.DungDanhMucProvider(new SqlDanhMucProvider(bad));

            DataManager.TaiLai();
            Assert.NotNull(DataManager.LoiTaiLanCuoi);

            var kq = LichChieuService.Them(1, 1, _today.AddHours(10));
            Assert.False(kq.ThanhCong);
        }
    }

    /// <summary>The screens working on the real SQL repository (no crash, data shown).</summary>
    [Collection("Sequential")]
    public class SqlFormSmokeTests : IDisposable
    {
        private readonly ILichChieuRepository _prevRepo;
        private readonly IDanhMucProvider _prevCatalog;

        public SqlFormSmokeTests(SqlTestDatabase db)
        {
            _prevRepo = DataManager.Repository;
            _prevCatalog = DataManager.DanhMucProvider;
            if (db.Available)
            {
                DataManager.DungRepository(new SqlLichChieuRepository(db.ConnectionString));
                DataManager.DungDanhMucProvider(new SqlDanhMucProvider(db.ConnectionString));
            }
        }

        public void Dispose()
        {
            DataManager.DungDanhMucProvider(_prevCatalog);
            DataManager.DungRepository(_prevRepo);
        }

        private static T Ctl<T>(Form f, string field) where T : class =>
            (T)f.GetType().GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(f)!;

        private static void RunSta(Action action)
        {
            Exception? err = null;
            var t = new Thread(() => { try { action(); } catch (Exception ex) { err = ex; } });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            if (err != null) throw new Exception("SQL form smoke test failed", err);
        }

        [SqlFact]
        public void ScheduleForm_ListsMoviesAndRoomsFromSql() => RunSta(() =>
        {
            using var f = new FormXepLich();
            f.Show();
            Assert.Equal(20, Ctl<ComboBox>(f, "cboPhim").Items.Count);
            Assert.Equal(5, Ctl<ComboBox>(f, "cboPhong").Items.Count);
            f.Close();
        });

        [SqlFact]
        public void ListForm_ShowsSeededShowtimesFromSql() => RunSta(() =>
        {
            using var f = new FormDanhSachLich();
            f.Show();
            var grid = Ctl<DataGridView>(f, "dgvDanhSach");
            Assert.True(grid.Rows.Count >= 5, $"Expected the 5 seeded showtimes, got {grid.Rows.Count}");
            f.Close();
        });
    }

    public class ConnectionConfigTests
    {
        private static string[] Lines(params string[] l) => l;

        [Fact]
        public void EnvironmentVariable_WinsOverFile()
        {
            string? kq = CauHinhLuuTru.LayConnectionString(
                k => k == CauHinhLuuTru.ENV_CONNECTION ? "  Server=A;  " : null,
                "x.txt", _ => true, _ => Lines("Server=B;"));
            Assert.Equal("Server=A;", kq);
        }

        [Fact]
        public void File_IsUsed_WhenNoEnvironmentVariable_SkippingBlankLines()
        {
            string? kq = CauHinhLuuTru.LayConnectionString(
                _ => null, "x.txt", _ => true, _ => Lines("", "   ", " Server=B; ", "Server=C;"));
            Assert.Equal("Server=B;", kq);
        }

        [Fact]
        public void NothingConfigured_ReturnsNull_SoAppFallsBackToJson()
        {
            Assert.Null(CauHinhLuuTru.LayConnectionString(_ => null, "x.txt", _ => false, _ => Lines()));
            Assert.Null(CauHinhLuuTru.LayConnectionString(_ => "   ", "x.txt", _ => true, _ => Lines("", " ")));
        }

        [Fact]
        public void UnreadableFile_IsTreatedAsNotConfigured() =>
            Assert.Null(CauHinhLuuTru.LayConnectionString(
                _ => null, "x.txt", _ => true, _ => throw new IOException("locked")));

        [Fact]
        public void Factory_ReturnsSqlWhenConfigured_JsonOtherwise()
        {
            string? prev = Environment.GetEnvironmentVariable(CauHinhLuuTru.ENV_CONNECTION);
            try
            {
                Environment.SetEnvironmentVariable(CauHinhLuuTru.ENV_CONNECTION, null);
                Assert.IsType<JsonLichChieuRepository>(CauHinhLuuTru.TaoRepository());
                Assert.IsType<MauDanhMucProvider>(CauHinhLuuTru.TaoDanhMucProvider());

                Environment.SetEnvironmentVariable(CauHinhLuuTru.ENV_CONNECTION, CauHinhLuuTru.MAU_CONNECTION_LOCAL);
                Assert.IsType<SqlLichChieuRepository>(CauHinhLuuTru.TaoRepository());
                Assert.IsType<SqlDanhMucProvider>(CauHinhLuuTru.TaoDanhMucProvider());
            }
            finally
            {
                Environment.SetEnvironmentVariable(CauHinhLuuTru.ENV_CONNECTION, prev);
            }
        }
    }
}
