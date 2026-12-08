using System.Drawing.Printing;
using RapPhim.Models;

namespace RapPhim
{
    public sealed class FormHoaDon : Form
    {
        private readonly BanVeHoaDon _giaoDich;
        private readonly LichChieu _lich;
        private readonly Dictionary<int, Ghe> _ghe;
        private readonly PrintDocument _printDocument = new();
        private readonly TextBox _txtNoiDung = new();
        private string[] _cacDongIn = Array.Empty<string>();
        private int _dongDangIn;

        public FormHoaDon(BanVeHoaDon giaoDich, LichChieu lich, IEnumerable<Ghe> ghe)
        {
            _giaoDich = giaoDich;
            _lich = lich;
            _ghe = ghe.ToDictionary(x => x.MaGhe);
            TaoGiaoDien();
            _txtNoiDung.Text = TaoNoiDung();
            _printDocument.PrintPage += InNoiDung;
        }

        private void TaoGiaoDien()
        {
            Text = "Ticket Invoice";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 620);
            BackColor = Color.FromArgb(18, 18, 20);
            var title = new Label { Text = "PAYMENT INVOICE", Dock = DockStyle.Top, Height = 56, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 15F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(24, 24, 28) };
            _txtNoiDung.SetBounds(24, 76, 472, 466);
            _txtNoiDung.Multiline = true;
            _txtNoiDung.ReadOnly = true;
            _txtNoiDung.ScrollBars = ScrollBars.Vertical;
            _txtNoiDung.Font = new Font("Consolas", 10F);
            _txtNoiDung.BackColor = Color.FromArgb(27, 27, 31);
            _txtNoiDung.ForeColor = Color.FromArgb(244, 244, 245);
            var btnIn = new Button { Text = "PRINT INVOICE", Font = new Font("Segoe UI", 10F, FontStyle.Bold), BackColor = Color.FromArgb(225, 29, 72), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnIn.FlatAppearance.BorderSize = 0;
            btnIn.SetBounds(230, 560, 140, 42);
            btnIn.Click += BtnIn_Click;
            var btnDong = new Button { Text = "CLOSE", Font = new Font("Segoe UI", 10F), BackColor = Color.FromArgb(63, 63, 70), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.SetBounds(380, 560, 116, 42);
            btnDong.Click += (_, _) => Close();
            Controls.AddRange(new Control[] { title, _txtNoiDung, btnIn, btnDong });
        }

        private string TaoNoiDung()
        {
            var hoaDon = _giaoDich.HoaDon;
            var dong = new List<string>
            {
                "CINEMA",
                $"Invoice No.: {hoaDon.MaHoaDon}",
                $"Date: {hoaDon.NgayLap:HH:mm:ss dd/MM/yyyy}",
                $"Movie: {_lich.TenPhim}",
                $"Room: {_lich.TenPhong}",
                $"Showtime: {_lich.GioBatDau:HH:mm dd/MM/yyyy} - {_lich.GioKetThuc:HH:mm}",
                $"Employee: {hoaDon.MaNhanVien}",
                new string('-', 42),
                "Seat                 Type             Price"
            };
            dong.AddRange(_giaoDich.Ve.Select(v =>
            {
                _ghe.TryGetValue(v.MaGhe, out var ghe);
                return $"{ghe?.TenGhe ?? v.MaGhe.ToString(),-20} {(ghe?.LoaiGhe == "Đôi" ? "Couple" : ghe?.LoaiGhe == "Thường" ? "Standard" : ghe?.LoaiGhe ?? ""),-12} {v.GiaVe,10:N0} VND";
            }));
            dong.AddRange(new[] { new string('-', 42), $"Quantity: {_giaoDich.Ve.Count} tickets", $"Payment: {hoaDon.PhuongThucTT switch { "Tiền mặt" => "Cash", "Chuyển khoản" => "Bank Transfer", "Thẻ" => "Card", _ => hoaDon.PhuongThucTT }}", $"GRAND TOTAL: {hoaDon.TongTien:N0} VND", string.Empty, "Thank you for your purchase. Enjoy the movie!" });
            return string.Join(Environment.NewLine, dong);
        }

        private void BtnIn_Click(object? sender, EventArgs e)
        {
            _cacDongIn = _txtNoiDung.Text.Split(Environment.NewLine);
            _dongDangIn = 0;
            using var preview = new PrintPreviewDialog { Document = _printDocument, Width = 900, Height = 700 };
            preview.ShowDialog(this);
        }

        private void InNoiDung(object? sender, PrintPageEventArgs e)
        {
            using var font = new Font("Consolas", 10F);
            float y = e.MarginBounds.Top;
            float lineHeight = font.GetHeight(e.Graphics ?? throw new InvalidOperationException("Print graphics are unavailable."));
            while (_dongDangIn < _cacDongIn.Length && y + lineHeight <= e.MarginBounds.Bottom)
            {
                e.Graphics.DrawString(_cacDongIn[_dongDangIn], font, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                _dongDangIn++;
            }
            e.HasMorePages = _dongDangIn < _cacDongIn.Length;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _printDocument.Dispose();
            base.Dispose(disposing);
        }
    }
}
