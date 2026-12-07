using System.Drawing.Printing;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    public sealed class InvoiceForm : Form
    {
        private readonly TicketSaleInvoice _transaction;
        private readonly LichChieu _showtime;
        private readonly Dictionary<int, Ghe> _seats;
        private readonly PrintDocument _printDocument = new();
        private readonly TextBox _contentTextBox = new();
        private string[] _printLines = Array.Empty<string>();
        private int _currentPrintLine;

        public InvoiceForm(TicketSaleInvoice transaction, LichChieu showtime, IEnumerable<Ghe> seats)
        {
            _transaction = transaction;
            _showtime = showtime;
            _seats = seats.ToDictionary(seat => seat.MaGhe);
            BuildInterface();
            ExitConfirmation.Attach(this);
            _contentTextBox.Text = BuildInvoiceText();
            _printDocument.PrintPage += PrintContent;
        }

        private void BuildInterface()
        {
            Text = "Ticket invoice";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 620);
            BackColor = Color.FromArgb(18, 18, 20);

            var title = new Label
            {
                Text = "PAYMENT INVOICE",
                Dock = DockStyle.Top,
                Height = 56,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(24, 24, 28)
            };
            _contentTextBox.SetBounds(24, 76, 472, 466);
            _contentTextBox.Multiline = true;
            _contentTextBox.ReadOnly = true;
            _contentTextBox.ScrollBars = ScrollBars.Vertical;
            _contentTextBox.Font = new Font("Consolas", 10F);
            _contentTextBox.BackColor = Color.FromArgb(27, 27, 31);
            _contentTextBox.ForeColor = Color.FromArgb(244, 244, 245);
            _contentTextBox.BorderStyle = BorderStyle.FixedSingle;

            var printButton = new Button
            {
                Text = "PRINT INVOICE",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(225, 29, 72),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            printButton.FlatAppearance.BorderSize = 0;
            printButton.SetBounds(230, 560, 140, 42);
            printButton.Click += OnPrintButtonClick;

            var closeButton = new Button
            {
                Text = "CLOSE",
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(63, 63, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.SetBounds(380, 560, 116, 42);
            closeButton.Click += (_, _) => Close();
            Controls.AddRange(new Control[] { title, _contentTextBox, printButton, closeButton });
        }

        private string BuildInvoiceText()
        {
            var invoice = _transaction.Invoice;
            var lines = new List<string>
            {
                "CINEMA",
                $"Invoice ID: {invoice.MaHoaDon}",
                $"Date: {invoice.NgayLap:HH:mm:ss dd/MM/yyyy}",
                $"Movie: {_showtime.TenPhim}",
                $"Room: {_showtime.TenPhong}",
                $"Showtime: {_showtime.GioBatDau:HH:mm dd/MM/yyyy} - {_showtime.GioKetThuc:HH:mm}",
                $"Staff: {(PhienDangNhap.MaNhanVien == invoice.MaNhanVien && !string.IsNullOrWhiteSpace(PhienDangNhap.HoTen) ? PhienDangNhap.HoTen : invoice.MaNhanVien.ToString())}",
                new string('-', 42),
                "Seat                Type            Price"
            };

            lines.AddRange(_transaction.Tickets.Select(ticket =>
            {
                _seats.TryGetValue(ticket.MaGhe, out var seat);
                string seatType = seat == null ? "" : GheService.DinhDangLoaiGhe(seat.LoaiGhe);
                return $"{seat?.TenGhe ?? ticket.MaGhe.ToString(),-20} {seatType,-12} {ticket.GiaVe,10:N0} VND";
            }));
            lines.AddRange(new[]
            {
                new string('-', 42),
                $"Quantity: {_transaction.Tickets.Count} ticket(s)",
                $"Payment method: {invoice.PhuongThucTT}",
                $"TOTAL: {invoice.TongTien:N0} VND",
                string.Empty,
                "Thank you. Enjoy the movie!"
            });
            return string.Join(Environment.NewLine, lines);
        }

        private void OnPrintButtonClick(object? sender, EventArgs e)
        {
            _printLines = _contentTextBox.Text.Split(Environment.NewLine);
            _currentPrintLine = 0;
            using var preview = new PrintPreviewDialog { Document = _printDocument, Width = 900, Height = 700 };
            preview.ShowDialog(this);
        }

        private void PrintContent(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;
            using var font = new Font("Consolas", 10F);
            float y = e.MarginBounds.Top;
            float lineHeight = font.GetHeight(e.Graphics);
            while (_currentPrintLine < _printLines.Length && y + lineHeight <= e.MarginBounds.Bottom)
            {
                e.Graphics.DrawString(_printLines[_currentPrintLine], font, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                _currentPrintLine++;
            }
            e.HasMorePages = _currentPrintLine < _printLines.Length;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _printDocument.Dispose();
            base.Dispose(disposing);
        }
    }
}
