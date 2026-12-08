using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    /// <summary>
    /// Màn hình bán vé: chọn phim/ngày/suất chiếu, chọn ghế và chuyển sang thanh toán.
    /// Ghế xám: còn trống; xanh: đang chọn; đỏ: đã bán.
    /// </summary>
    public sealed class FormBanVe : Form
    {
        private readonly int _maNhanVien;
        private readonly ComboBox _cboPhim = new();
        private readonly DateTimePicker _dtpNgay = new();
        private readonly ComboBox _cboSuat = new();
        private readonly Label _lblPhong = new();
        private readonly Label _lblTongTien = new();
        private readonly Label _lblTrangThai = new();
        private readonly FlowLayoutPanel _flpGhe = new();
        private readonly Button _btnThanhToan = new();
        private readonly Button _btnLamMoi = new();
        private readonly Panel _seatHost = new();
        private readonly Panel _seatArea = new();
        private readonly Label _screen = new();
        private readonly ToolTip _toolTipGhe = new();
        private readonly HashSet<int> _gheDangChon = new();
        private readonly Dictionary<int, Button> _nutGhe = new();
        private LichChieu? _lichDangChon;
        private List<Ghe> _gheTrongPhong = new();
        private HashSet<int> _gheDaBan = new();
        private int _soCotPhong;

        private static readonly Color Nen = Color.FromArgb(18, 18, 20);
        private static readonly Color Xam = Color.FromArgb(82, 82, 91);
        private static readonly Color Xanh = Color.FromArgb(22, 163, 74);
        private static readonly Color Do = Color.FromArgb(220, 38, 38);
        private static readonly Color Chu = Color.FromArgb(244, 244, 245);

        public FormBanVe(int maNhanVien = 1)
        {
            _maNhanVien = maNhanVien;
            TaoGiaoDien();
            ExitConfirmation.Attach(this);
            NapDanhSachPhim();
            NapSuatChieu();
        }

        private void TaoGiaoDien()
        {
            Text = "Ticket Sales";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 700);
            BackColor = Nen;
            ForeColor = Chu;
            Font = new Font("Segoe UI", 9.5F);

            var header = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(24, 24, 28) };
            var title = new Label
            {
                Text = "🎟️  TICKET SALES",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Chu
            };
            header.Controls.Add(title);

            var filter = new Panel { Dock = DockStyle.Top, Height = 112, Padding = new Padding(24, 12, 24, 8), BackColor = Color.FromArgb(30, 30, 34) };
            AddFilter(filter, "MOVIE", _cboPhim, 24, 8, 330, 34);
            AddFilter(filter, "DATE", _dtpNgay, 380, 8, 220, 34);
            AddFilter(filter, "SHOWTIME", _cboSuat, 625, 8, 350, 34);
            _dtpNgay.Format = DateTimePickerFormat.Custom;
            _dtpNgay.CustomFormat = "dd/MM/yyyy";
            _dtpNgay.Value = DateTime.Today;
            _dtpNgay.ValueChanged += (_, _) => NapSuatChieu();
            _cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboPhim.SelectedIndexChanged += (_, _) => NapSuatChieu();
            _cboSuat.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboSuat.SelectedIndexChanged += (_, _) => HienThiSoDoGhe();

            var info = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(24, 8, 24, 8), BackColor = Color.FromArgb(24, 24, 28) };
            _lblPhong.Dock = DockStyle.Fill;
            _lblPhong.TextAlign = ContentAlignment.MiddleLeft;
            _lblPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _lblPhong.ForeColor = Color.FromArgb(250, 204, 21);
            info.Controls.Add(_lblPhong);

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 78, Padding = new Padding(24, 12, 24, 12), BackColor = Color.FromArgb(30, 30, 34) };
            _lblTongTien.SetBounds(20, 15, 500, 45);
            _lblTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _lblTongTien.ForeColor = Color.FromArgb(52, 211, 153);
            _btnThanhToan.Text = "PROCEED TO PAYMENT";
            _btnThanhToan.SetBounds(0, 14, 220, 44);
            _btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnThanhToan.BackColor = Color.FromArgb(225, 29, 72);
            _btnThanhToan.ForeColor = Color.White;
            _btnThanhToan.FlatStyle = FlatStyle.Flat;
            _btnThanhToan.FlatAppearance.BorderSize = 0;
            _btnThanhToan.Click += BtnThanhToan_Click;
            bottom.Resize += (_, _) => _btnThanhToan.Left = bottom.ClientSize.Width - _btnThanhToan.Width - 20;
            bottom.Controls.AddRange(new Control[] { _lblTongTien, _btnThanhToan });

            var legend = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(24, 8, 0, 0), BackColor = Nen, WrapContents = false };
            ThemChuGiai(legend, Xam, "Standard / Available");
            ThemChuGiaiVien(legend, Color.FromArgb(250, 204, 21), "VIP (+20,000 VND)");
            ThemChuGiaiVien(legend, Color.FromArgb(192, 132, 252), "Couple (+40,000 VND)");
            ThemChuGiai(legend, Xanh, "Selected");
            ThemChuGiai(legend, Do, "Sold");

            _btnLamMoi.Text = "↻  REFRESH SEAT MAP";
            _btnLamMoi.AutoSize = true;
            _btnLamMoi.Height = 32;
            _btnLamMoi.Margin = new Padding(12, 0, 0, 0);
            _btnLamMoi.Padding = new Padding(10, 0, 10, 0);
            _btnLamMoi.FlatStyle = FlatStyle.Flat;
            _btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(82, 82, 91);
            _btnLamMoi.ForeColor = Color.White;
            _btnLamMoi.BackColor = Color.FromArgb(39, 39, 42);
            _btnLamMoi.Click += (_, _) => LamMoiSoDoGhe();
            legend.Controls.Add(_btnLamMoi);

            // Khu vực ghế được gom vào một khung có chiều rộng cố định và căn giữa,
            // tránh tình trạng sơ đồ bị dồn sang phải khi cửa sổ phóng to.
            _seatHost.Dock = DockStyle.Fill;
            _seatHost.Padding = new Padding(18, 12, 18, 12);
            _seatHost.BackColor = Nen;
            _seatHost.AutoScroll = true;

            _seatArea.Width = 920;
            _seatArea.Height = 160;
            _seatArea.BackColor = Nen;

            _screen.Text = "SCREEN";
            _screen.Height = 42;
            _screen.Left = 80;
            _screen.Top = 8;
            _screen.TextAlign = ContentAlignment.MiddleCenter;
            _screen.BackColor = Color.FromArgb(63, 63, 70);
            _screen.ForeColor = Color.White;
            _screen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            _lblTrangThai.Text = "Please select a movie and showtime.";
            _lblTrangThai.SetBounds(0, 58, 920, 30);
            _lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
            _lblTrangThai.ForeColor = Color.FromArgb(161, 161, 170);
            _lblTrangThai.Font = new Font("Segoe UI", 9F);

            _flpGhe.SetBounds(0, 96, 920, 10);
            _flpGhe.AutoSize = true;
            _flpGhe.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _flpGhe.FlowDirection = FlowDirection.TopDown;
            _flpGhe.WrapContents = false;
            _flpGhe.Padding = new Padding(0, 8, 0, 18);
            _flpGhe.Margin = Padding.Empty;

            _seatArea.Controls.Add(_flpGhe);
            _seatArea.Controls.Add(_lblTrangThai);
            _seatArea.Controls.Add(_screen);
            _seatHost.Controls.Add(_seatArea);

            void CenterSeatArea()
            {
                _seatArea.Left = Math.Max(0, (_seatHost.ClientSize.Width - _seatArea.Width) / 2);
                _seatArea.Top = 8;
            }
            _seatHost.Resize += (_, _) => CenterSeatArea();
            _seatArea.SizeChanged += (_, _) => CenterSeatArea();
            CenterSeatArea();

            // Ba bộ lọc tự chia đều chiều rộng, không bị dồn về góc trái ở màn hình lớn.
            void ArrangeFilters()
            {
                int gap = 22;
                int colWidth = Math.Max(180, (filter.ClientSize.Width - 48 - gap * 2) / 3);
                var labels = filter.Controls.OfType<Label>().OrderBy(c => c.Left).ToList();
                Control[] inputs = { _cboPhim, _dtpNgay, _cboSuat };
                for (int i = 0; i < 3; i++)
                {
                    int x = 24 + i * (colWidth + gap);
                    if (i < labels.Count) labels[i].SetBounds(x, 8, colWidth, 20);
                    inputs[i].SetBounds(x, 33, colWidth, 32);
                }
            }
            filter.Resize += (_, _) => ArrangeFilters();
            ArrangeFilters();

            Controls.Add(_seatHost);
            Controls.Add(legend);
            Controls.Add(bottom);
            Controls.Add(info);
            Controls.Add(filter);
            Controls.Add(header);
            CapNhatTongTien();
        }

        private static void AddFilter(Control parent, string caption, Control control, int x, int y, int width, int height)
        {
            var label = new Label { Text = caption, Location = new Point(x, y), Size = new Size(width, 22), ForeColor = Color.FromArgb(161, 161, 170), Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            control.SetBounds(x, y + 25, width, height);
            control.Font = new Font("Segoe UI", 10F);
            control.BackColor = Color.FromArgb(39, 39, 42);
            control.ForeColor = Color.White;
            parent.Controls.Add(label);
            parent.Controls.Add(control);
        }

        private static void ThemChuGiai(FlowLayoutPanel parent, Color color, string text)
        {
            var swatch = new Panel { Size = new Size(18, 18), BackColor = color, Margin = new Padding(0, 4, 6, 0) };
            var label = new Label { Text = text, AutoSize = true, ForeColor = Chu, Margin = new Padding(0, 3, 24, 0) };
            parent.Controls.Add(swatch);
            parent.Controls.Add(label);
        }

        private static void ThemChuGiaiVien(FlowLayoutPanel parent, Color borderColor, string text)
        {
            var swatch = new Panel
            {
                Size = new Size(18, 18),
                BackColor = Xam,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 4, 6, 0)
            };
            swatch.Paint += (_, e) =>
            {
                using var pen = new Pen(borderColor, 2);
                e.Graphics.DrawRectangle(pen, 1, 1, swatch.Width - 3, swatch.Height - 3);
            };
            var label = new Label { Text = text, AutoSize = true, ForeColor = Chu, Margin = new Padding(0, 3, 18, 0) };
            parent.Controls.Add(swatch);
            parent.Controls.Add(label);
        }

        private void NapDanhSachPhim()
        {
            try
            {
                DataManager.TaiLai();
                _cboPhim.Items.Clear();
                foreach (var phim in DataManager.DanhSachPhim.OrderBy(p => p.TenPhim))
                    _cboPhim.Items.Add(new MucPhim(phim));
                if (_cboPhim.Items.Count > 0) _cboPhim.SelectedIndex = 0;
                else _lblTrangThai.Text = "No movies found. Please add a movie first.";
            }
            catch (Exception ex)
            {
                _lblTrangThai.Text = "Unable to load movies: " + ex.Message;
            }
        }

        private void NapSuatChieu()
        {
            _gheDangChon.Clear();
            _cboSuat.Items.Clear();
            _nutGhe.Clear();
            _flpGhe.Controls.Clear();
            _lichDangChon = null;
            _lblPhong.Text = string.Empty;
            CapNhatTongTien();

            if (_cboPhim.SelectedItem is not MucPhim muc) return;
            try
            {
                var lich = LichChieuService.LaySuatSapChieu(_dtpNgay.Value.Date, muc.Phim.MaPhim);
                foreach (var item in lich) _cboSuat.Items.Add(new MucSuat(item));
                if (_cboSuat.Items.Count > 0) _cboSuat.SelectedIndex = 0;
                else _lblTrangThai.Text = "No upcoming showtimes available for the selected date.";
            }
            catch (Exception ex)
            {
                _lblTrangThai.Text = "Unable to load showtimes: " + ex.Message;
            }
        }

        private void HienThiSoDoGhe()
        {
            _gheDangChon.Clear();
            _nutGhe.Clear();
            _flpGhe.Controls.Clear();
            CapNhatTongTien();
            if (_cboSuat.SelectedItem is not MucSuat muc) return;

            _lichDangChon = muc.Lich;
            try
            {
                DataManager.TaiLai();
                _lichDangChon = DataManager.DanhSachLichChieu.FirstOrDefault(x => x.MaLichChieu == muc.Lich.MaLichChieu) ?? muc.Lich;
                var phong = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == _lichDangChon.MaPhong);
                if (phong == null)
                {
                    _lblTrangThai.Text = "Screening room not found for this showtime.";
                    return;
                }

                DataManager.TaiLaiGhe();
                if (!string.IsNullOrWhiteSpace(DataManager.LoiTaiLanCuoi) &&
                    DataManager.LoiTaiLanCuoi.Contains("load seats from SQL Server", StringComparison.OrdinalIgnoreCase))
                {
                    _lblTrangThai.Text = DataManager.LoiTaiLanCuoi;
                    return;
                }
                _soCotPhong = phong.SoCot;
                _gheTrongPhong = DataManager.DanhSachGhe
                    .Where(g => g.MaPhong == phong.MaPhong)
                    .OrderBy(g => g.HangGhe).ThenBy(g => g.SoCot).ToList();
                if (_gheTrongPhong.Count == 0)
                {
                    int cot = phong.SoCot > 0 ? phong.SoCot : Math.Min(10, Math.Max(1, phong.SoGhe));
                    int hang = phong.SoHang > 0 ? phong.SoHang : (int)Math.Ceiling(phong.SoGhe / (double)cot);
                    GheService.TaoVaLuuGheChoPhong(phong.MaPhong, hang, cot);
                    DataManager.TaiLaiGhe();
                    _gheTrongPhong = DataManager.DanhSachGhe
                        .Where(g => g.MaPhong == phong.MaPhong)
                        .OrderBy(g => g.HangGhe).ThenBy(g => g.SoCot).ToList();
                }

                _gheDaBan = PaymentService.GetSoldTickets(_lichDangChon.MaLichChieu).Select(v => v.MaGhe).ToHashSet();
                _lblPhong.Text = $"Movie: {_lichDangChon.TenPhim}     |     Room: {phong.TenPhong}     |     Showtime: {_lichDangChon.GioBatDau:HH:mm}";
                VeSoDoGhe();
            }
            catch (Exception ex)
            {
                _lblTrangThai.Text = "Unable to load seat map: " + ex.Message;
            }
        }

        private void VeSoDoGhe()
        {
            const int seatWidth = 48;
            const int seatHeight = 36;
            const int seatGap = 8;
            const int labelWidth = 28;
            const int labelGap = 8;

            int maxCols = Math.Max(_soCotPhong, _gheTrongPhong
                .GroupBy(g => g.HangGhe)
                .Select(row => row.Count())
                .DefaultIfEmpty(0)
                .Max());

            int maxWidth = SeatMapLogic.TinhChieuRong(maxCols, seatWidth, seatGap);
            _seatArea.Width = maxWidth;
            _screen.Width = maxWidth - 160;
            _screen.Left = 80;
            _lblTrangThai.Width = maxWidth;
            _flpGhe.Width = maxWidth;
            _flpGhe.Left = 0;

            decimal giaVeGoc = 0;
            try
            {
                if (_lichDangChon != null)
                    giaVeGoc = DataManager.TicketSalesRepository.GetBaseTicketPrice(_lichDangChon.MaLichChieu);
            }
            catch { /* Keep surcharge in the tooltip if the price provider is unavailable. */ }

            _flpGhe.SuspendLayout();
            _flpGhe.Controls.Clear();

            foreach (var group in _gheTrongPhong.GroupBy(g => g.HangGhe).OrderBy(g => g.Key))
            {
                var gheTheoHang = group.OrderBy(g => g.SoCot).ToList();
                var row = new Panel
                {
                    Width = maxWidth,
                    Height = 44,
                    Margin = new Padding(0, 3, 0, 3),
                    BackColor = Nen
                };

                int rowContentWidth = labelWidth + labelGap +
                    gheTheoHang.Count * seatWidth + Math.Max(0, gheTheoHang.Count - 1) * seatGap;
                int startX = Math.Max(0, (row.Width - rowContentWidth) / 2);
                var rowLabel = new Label
                {
                    Text = group.Key,
                    Bounds = new Rectangle(startX, 5, labelWidth, 34),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(250, 204, 21),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                row.Controls.Add(rowLabel);
                int x = startX + labelWidth + labelGap;

                foreach (var ghe in gheTheoHang)
                {
                    bool sold = _gheDaBan.Contains(ghe.MaGhe);
                    bool unavailable = ghe.TrangThai != "Trống";
                    var button = new Button
                    {
                        Text = ghe.TenGhe,
                        Tag = ghe,
                        Bounds = new Rectangle(x, 4, seatWidth, seatHeight),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                        ForeColor = Color.White,
                        BackColor = sold ? Do : unavailable ? Color.FromArgb(39, 39, 42) : Xam,
                        Enabled = !sold && !unavailable,
                        Cursor = sold || unavailable ? Cursors.Default : Cursors.Hand
                    };

                    Color borderColor = ghe.LoaiGhe switch
                    {
                        "VIP" => Color.FromArgb(250, 204, 21),
                        "Đôi" => Color.FromArgb(192, 132, 252),
                        _ => Color.FromArgb(113, 113, 122)
                    };
                    button.FlatAppearance.BorderSize = 2;
                    button.FlatAppearance.BorderColor = sold ? Do : borderColor;
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 70);

                    decimal gia = giaVeGoc + ghe.GiaPhuThu;
                    string seatType = ghe.LoaiGhe switch
                    {
                        "VIP" => "VIP",
                        "Đôi" => "Couple",
                        _ => "Standard"
                    };
                    _toolTipGhe.SetToolTip(button,
                        $"Seat {ghe.TenGhe} - {seatType} - {gia:N0} VND" +
                        (sold ? " - Sold" : unavailable ? " - Unavailable" : string.Empty));

                    button.Click += (_, _) => ChonBoChonGhe(ghe);
                    _nutGhe[ghe.MaGhe] = button;
                    row.Controls.Add(button);
                    x += seatWidth + seatGap;
                }
                _flpGhe.Controls.Add(row);
            }

            _flpGhe.ResumeLayout();
            _seatArea.Height = Math.Max(160, _flpGhe.Bottom + 12);
            _lblTrangThai.Text = $"Total seats: {_gheTrongPhong.Count}     |     Sold: {_gheDaBan.Count}     |     Available: {_gheTrongPhong.Count - _gheDaBan.Count}";
        }

        private void ChonBoChonGhe(Ghe ghe)
        {
            if (!SeatMapLogic.CoTheChon(ghe, _gheDaBan)) return;
            SeatMapLogic.Toggle(_gheDangChon, ghe.MaGhe);
            if (_nutGhe.TryGetValue(ghe.MaGhe, out var button))
            {
                button.BackColor = _gheDangChon.Contains(ghe.MaGhe) ? Xanh : Xam;
                button.FlatAppearance.BorderColor = _gheDangChon.Contains(ghe.MaGhe)
                    ? Color.FromArgb(74, 222, 128)
                    : ghe.LoaiGhe switch
                    {
                        "VIP" => Color.FromArgb(250, 204, 21),
                        "Đôi" => Color.FromArgb(192, 132, 252),
                        _ => Color.FromArgb(113, 113, 122)
                    };
            }
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal total = 0;
            if (_lichDangChon != null)
            {
                try
                {
                    var giaGoc = DataManager.TicketSalesRepository.GetBaseTicketPrice(_lichDangChon.MaLichChieu);
                    total = _gheTrongPhong.Where(g => _gheDangChon.Contains(g.MaGhe)).Sum(g => giaGoc + g.GiaPhuThu);
                }
                catch { }
            }
            _lblTongTien.Text = $"Selected: {_gheDangChon.Count} seat(s)    |    Subtotal: {total:N0} VND";
            _btnThanhToan.Enabled = _gheDangChon.Count > 0 && _lichDangChon != null;
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_lichDangChon == null || _gheDangChon.Count == 0) return;
            var selected = _gheTrongPhong.Where(g => _gheDangChon.Contains(g.MaGhe)).ToList();
            using var form = new PaymentForm(_lichDangChon.MaLichChieu, selected, _maNhanVien);
            form.ShowDialog(this);
            // Luôn tải lại kể cả khi thanh toán thất bại hoặc nhân viên đóng form.
            LamMoiSoDoGhe();
        }

        private void LamMoiSoDoGhe()
        {
            _gheDangChon.Clear();
            try
            {
                DataManager.TaiLaiGhe();
                if (_lichDangChon != null)
                {
                    var currentRoom = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == _lichDangChon.MaPhong);
                    if (currentRoom != null) _soCotPhong = currentRoom.SoCot;
                    _gheDaBan = PaymentService.GetSoldTickets(_lichDangChon.MaLichChieu)
                        .Select(v => v.MaGhe).ToHashSet();
                }
                HienThiSoDoGhe();
            }
            catch (Exception ex)
            {
                _lblTrangThai.Text = "Unable to refresh seat map: " + ex.Message;
            }
        }

        private sealed record MucPhim(Phim Phim)
        {
            public override string ToString() => Phim.TenPhim;
        }

        private sealed record MucSuat(LichChieu Lich)
        {
            public override string ToString() => $"{Lich.GioBatDau:HH:mm} - {Lich.GioKetThuc:HH:mm} | {Lich.TenPhong}";
        }
    }
}
