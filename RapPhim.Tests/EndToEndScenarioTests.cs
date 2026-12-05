using System.Reflection;
using System.Windows.Forms;
using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim.Tests
{
    [Collection("Serial")]
    public class EndToEndScenarioTests : IClassFixture<SqlTestDatabase>
    {
        private readonly SqlTestDatabase _db;

        public EndToEndScenarioTests(SqlTestDatabase db)
        {
            _db = db;
        }

        private static void RunSta(Action action)
        {
            Exception? err = null;
            var t = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { err = ex; }
            });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            if (err != null) throw new Exception("E2E STA step failed: " + err.Message, err);
        }

        private static T Field<T>(object obj, string name) where T : class =>
            (T)(obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(obj)
                ?? throw new InvalidOperationException($"Field {name} not found on {obj.GetType().Name}"));

        [SqlFact]
        public void Full7StepUserScenario_WorksEndToEndAgainstSqlServer()
        {
            string conn = _db.ConnectionString;
            string? oldEnv = Environment.GetEnvironmentVariable("RAPPHIM_CONNECTION_STRING");
            Environment.SetEnvironmentVariable("RAPPHIM_CONNECTION_STRING", conn);

            var oldPhimRepo = DataManager.PhimRepo;
            var oldPhongRepo = DataManager.PhongChieuRepo;
            var oldGheRepo = DataManager.GheRepo;
            var oldDanhMuc = DataManager.DanhMucProvider;
            var oldLichRepo = DataManager.Repository;
            var oldTicketRepo = DataManager.TicketSalesRepository;
            var oldVeProvider = DataManager.VeDaBanProvider;
            var oldNow = LichChieuService.Now;

            try
            {
                DataManager.PhimRepo = new SqlPhimRepository(conn);
                DataManager.PhongChieuRepo = new SqlPhongChieuRepository(conn);
                DataManager.GheRepo = new SqlGheRepository(conn);
                DataManager.DungDanhMucProvider(new SqlDanhMucProvider(conn));
                DataManager.DungRepository(new SqlLichChieuRepository(conn));
                DataManager.UseTicketSalesRepository(new SqlTicketSalesRepository(conn));
                DataManager.DungVeDaBanProvider(new SqlSoldTicketCounterProvider(conn));
                LichChieuService.Now = () => DateTime.Now;
                DataManager.TaiLai();
                DataManager.TaiLaiGhe();

                // Step 1: Login, Role Permissions, admin/admin123 (reject 123456)
                Assert.Null(XacThucService.DangNhap("admin", "123456", conn, out _));

                var staff = XacThucService.DangNhap("staff1", "123456", conn, out string staffErr);
                Assert.NotNull(staff);
                Assert.Equal(string.Empty, staffErr);
                PhienDangNhap.DatNguoiDung(staff!);
                Assert.False(PhienDangNhap.LaQuanLy);

                RunSta(() =>
                {
                    using var f1 = new Form1();
                    f1.Show();
                    var nav = Field<FlowLayoutPanel>(f1, "_navigation");
                    Assert.Equal(1, nav.Controls.Cast<Control>().Count(c => c.Visible));
                    f1.Close();
                });

                PhienDangNhap.DangXuat();
                var admin = XacThucService.DangNhap("admin", "admin123", conn, out string adminErr);
                Assert.NotNull(admin);
                Assert.Equal(string.Empty, adminErr);
                PhienDangNhap.DatNguoiDung(admin!);
                Assert.True(PhienDangNhap.LaQuanLy);

                RunSta(() =>
                {
                    using var f1 = new Form1();
                    f1.Show();
                    var nav = Field<FlowLayoutPanel>(f1, "_navigation");
                    Assert.Equal(7, nav.Controls.Cast<Control>().Count(c => c.Visible));
                    f1.Close();
                });

                // Step 2: 20 Movies + 20 Real Posters + Stopped Movie Blocked
                Assert.Equal(20, DataManager.DanhSachPhim.Count);
                foreach (var p in DataManager.DanhSachPhim)
                {
                    string? resolved = PhimService.TimDuongDanPoster(p.PosterPath);
                    Assert.False(string.IsNullOrWhiteSpace(resolved), $"Poster missing for movie {p.TenPhim} ({p.PosterPath})");
                    Assert.True(File.Exists(resolved), $"Poster file not found on disk: {resolved}");
                }

                var coco = DataManager.DanhSachPhim.First(p => p.TenPhim == "Coco");
                var stopRes = PhimService.CapNhat(coco.MaPhim, coco.TenPhim, coco.ThoiLuong, coco.TheLoai,
                    coco.DaoDien, coco.NgayKhoiChieu, coco.PosterPath, coco.MoTa, "Stopped");
                Assert.True(stopRes.ThanhCong, stopRes.ThongBao);
                DataManager.TaiLai();

                DateTime tomorrow10 = DateTime.Today.AddDays(1).AddHours(10);
                Assert.False(LichChieuService.KiemTraKhaDung(coco.MaPhim, 1, tomorrow10).ThanhCong);

                RunSta(() =>
                {
                    using var fXep = new FormXepLich();
                    fXep.Show();
                    var cboPhim = Field<ComboBox>(fXep, "cboPhim");
                    var movieNames = cboPhim.Items.Cast<Phim>().Select(m => m.TenPhim).ToList();
                    Assert.DoesNotContain("Coco", movieNames);
                    fXep.Close();
                });

                Assert.True(PhimService.CapNhat(coco.MaPhim, coco.TenPhim, coco.ThoiLuong, coco.TheLoai,
                    coco.DaoDien, coco.NgayKhoiChieu, coco.PosterPath, coco.MoTa, "Now Showing").ThanhCong);

                // Step 3: 5 Rooms (IMAX 200 seats) + Add Test Room 6 (40 seats) + Maintenance Block
                Assert.Equal(5, DataManager.DanhSachPhongChieu.Count);
                Assert.Equal(200, DataManager.DanhSachGhe.Count(g => g.MaPhong == 3));

                var addRoom = PhongChieuService.Them("Test Room 6", "2D", 5, 8, "Active");
                Assert.True(addRoom.ThanhCong, addRoom.ThongBao);
                DataManager.TaiLai();
                DataManager.TaiLaiGhe();

                var room6 = DataManager.DanhSachPhongChieu.First(r => r.TenPhong == "Test Room 6");
                var room6Seats = DataManager.DanhSachGhe.Where(g => g.MaPhong == room6.MaPhong).ToList();
                Assert.Equal(40, room6Seats.Count);

                Assert.True(PhongChieuService.CapNhat(room6.MaPhong, room6.TenPhong, room6.LoaiPhong, 5, 8, "Maintenance").ThanhCong);
                DataManager.TaiLai();
                var joker = DataManager.DanhSachPhim.First(p => p.TenPhim == "Joker");
                Assert.False(LichChieuService.KiemTraKhaDung(joker.MaPhim, room6.MaPhong, tomorrow10).ThanhCong);

                RunSta(() =>
                {
                    using var fXep = new FormXepLich();
                    fXep.Show();
                    var cboPhong = Field<ComboBox>(fXep, "cboPhong");
                    var roomNames = cboPhong.Items.Cast<PhongChieu>().Select(r => r.TenPhong).ToList();
                    Assert.DoesNotContain("Test Room 6", roomNames);
                    fXep.Close();
                });

                Assert.True(PhongChieuService.CapNhat(room6.MaPhong, room6.TenPhong, room6.LoaiPhong, 5, 8, "Active").ThanhCong);
                DataManager.TaiLai();

                // Step 4: Schedule Joker 10:00 Tomorrow + Reject Conflict 11:00
                var schedOk = LichChieuService.Them(joker.MaPhim, room6.MaPhong, tomorrow10);
                Assert.True(schedOk.ThanhCong, schedOk.ThongBao);

                var schedConflict = LichChieuService.Them(joker.MaPhim, room6.MaPhong, tomorrow10.AddHours(1));
                Assert.False(schedConflict.ThanhCong);

                DataManager.TaiLai();
                Assert.Equal(51, DataManager.DanhSachLichChieu.Count);
                var jokerShow = DataManager.DanhSachLichChieu.First(l => l.MaPhong == room6.MaPhong && l.GioBatDau == tomorrow10);
                Assert.Equal(0, jokerShow.SoVeDaBan);

                // Step 5: Sell 2 Tickets (Standard + VIP) -> Invoice -> Seats Sold -> Showtime Locked
                var tkRepo = new SqlThongKeRepository(conn);
                var statsBefore = tkRepo.LayBaoCao(DateTime.Today, DateTime.Today);

                var stdSeat = room6Seats.First(g => g.LoaiGhe == "Thường");
                var vipSeat = room6Seats.First(g => g.LoaiGhe == "VIP");
                Assert.Equal("Standard", GheService.DinhDangLoaiGhe(stdSeat.LoaiGhe));
                Assert.Equal("VIP", GheService.DinhDangLoaiGhe(vipSeat.LoaiGhe));

                var payRes = PaymentService.ProcessPayment(jokerShow.MaLichChieu, admin!.MaNhanVien, new[] { stdSeat, vipSeat }, "Cash");
                Assert.True(payRes.Succeeded, payRes.Message);
                Assert.NotNull(payRes.Transaction);

                decimal expectedInvoiceTotal = payRes.Transaction!.Invoice.TongTien;
                Assert.True(expectedInvoiceTotal > 0);

                RunSta(() =>
                {
                    using var invForm = new InvoiceForm(payRes.Transaction!, jokerShow, new[] { stdSeat, vipSeat });
                    var txt = Field<TextBox>(invForm, "_contentTextBox").Text;
                    Assert.Contains("Staff: Cinema Manager", txt);
                    Assert.Contains("Standard", txt);
                    Assert.Contains("VIP", txt);
                    Assert.Contains("Joker", txt);
                    Assert.Contains("Test Room 6", txt);
                });

                var soldSeatIds = PaymentService.GetSoldTickets(jokerShow.MaLichChieu).Select(v => v.MaGhe).ToHashSet();
                Assert.Contains(stdSeat.MaGhe, soldSeatIds);
                Assert.Contains(vipSeat.MaGhe, soldSeatIds);

                Assert.False(LichChieuService.CapNhat(jokerShow.MaLichChieu, joker.MaPhim, room6.MaPhong, tomorrow10.AddHours(5)).ThanhCong);
                Assert.False(LichChieuService.Xoa(jokerShow.MaLichChieu).ThanhCong);

                // Step 6: Revenue Statistics Reflects New Sale Immediately
                var statsAfter = tkRepo.LayBaoCao(DateTime.Today, DateTime.Today);
                Assert.Equal(statsBefore.TongQuan.SoVe + 2, statsAfter.TongQuan.SoVe);
                Assert.Equal(statsBefore.TongQuan.SoHoaDon + 1, statsAfter.TongQuan.SoHoaDon);
                Assert.Equal(statsBefore.TongQuan.DoanhThu + expectedInvoiceTotal, statsAfter.TongQuan.DoanhThu);
                Assert.Contains(statsAfter.TheoPhim, m => m.TenPhim == "Joker" && m.SoVe >= 2);

                // Step 7: Employee Management & Auto-Hash Upgrade
                var nvRepo = new NhanVienRepository(conn);
                var allStaff = nvRepo.LayTatCa();
                Assert.Equal(3, allStaff.Count);
                Assert.Equal(0, nvRepo.DemQuanLyHoatDongKhac(admin.MaNhanVien));

                var adminRelogin = XacThucService.DangNhap("admin", "admin123", conn, out _);
                Assert.NotNull(adminRelogin);
            }
            finally
            {
                Environment.SetEnvironmentVariable("RAPPHIM_CONNECTION_STRING", oldEnv);
                PhienDangNhap.DangXuat();
                DataManager.PhimRepo = oldPhimRepo;
                DataManager.PhongChieuRepo = oldPhongRepo;
                DataManager.GheRepo = oldGheRepo;
                DataManager.DungDanhMucProvider(oldDanhMuc);
                DataManager.DungRepository(oldLichRepo);
                DataManager.UseTicketSalesRepository(oldTicketRepo);
                DataManager.DungVeDaBanProvider(oldVeProvider);
                LichChieuService.Now = oldNow;
                DataManager.TaiLai();
            }
        }
    }
}
