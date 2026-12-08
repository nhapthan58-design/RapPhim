using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim
{
    public sealed class FormThanhToan : Form
    {
        private readonly int _maLichChieu;
        private readonly int _maNhanVien;
        private readonly List<Ghe> _danhSachGhe;
        private readonly DataGridView _dgvVe = new();
        private readonly Label _lblThongTin = new();
        private readonly Label _lblTongTien = new();
        private readonly ComboBox _cboPhuongThuc = new();
        private readonly Button _btnThanhToan = new();

        public FormThanhToan(int maLichChieu, IReadOnlyCollection<int> maGheChon, int maNhanVien)
            : this(maLichChieu,
                DataManager.DanhSachGhe.Where(g => maGheChon.Contains(g.MaGhe)).ToList(),
                maNhanVien)
        {
        }

        public FormThanhToan(int maLichChieu, IReadOnlyCollection<Ghe> danhSachGhe, int maNhanVien)
        {
            _maLichChieu = maLichChieu;
            _maNhanVien = maNhanVien;
            _danhSachGhe = danhSachGhe.ToList();
            TaoGiaoDien();
            NapDuLieu();
        }

        private void TaoGiaoDien()
        {
            Text = "Ticket Payment";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(760, 520);
            BackColor = Color.FromArgb(18, 18, 20);
            ForeColor = Color.FromArgb(244, 244, 245);

            var topBar = new Panel { BackColor = Color.FromArgb(225, 29, 72), Dock = DockStyle.Top, Height = 4 };
            var title = new Label
            {
                Text = "TICKET PAYMENT",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(244, 244, 245),
                BackColor = Color.FromArgb(24, 24, 28),
                Dock = DockStyle.Top,
                Height = 58,
                TextAlign = ContentAlignment.MiddleCenter
            };
            _lblThongTin.SetBounds(24, 78, 712, 52);
            _lblThongTin.Font = new Font("Segoe UI", 10F);
            _lblThongTin.ForeColor = Color.FromArgb(212, 212, 216);

            _dgvVe.SetBounds(24, 142, 712, 250);
            _dgvVe.ReadOnly = true;
            _dgvVe.AllowUserToAddRows = false;
            _dgvVe.AllowUserToDeleteRows = false;
            _dgvVe.MultiSelect = false;
            _dgvVe.RowHeadersVisible = false;
            _dgvVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvVe.BackgroundColor = Color.FromArgb(18, 18, 20);
            _dgvVe.BorderStyle = BorderStyle.None;
            _dgvVe.EnableHeadersVisualStyles = false;
            _dgvVe.ColumnHeadersHeight = 38;
            _dgvVe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 39, 42);
            _dgvVe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvVe.DefaultCellStyle.BackColor = Color.FromArgb(24, 24, 28);
            _dgvVe.DefaultCellStyle.ForeColor = Color.FromArgb(228, 228, 231);
            _dgvVe.DefaultCellStyle.SelectionBackColor = Color.FromArgb(159, 18, 57);
            _dgvVe.DefaultCellStyle.SelectionForeColor = Color.White;
            _dgvVe.RowTemplate.Height = 34;

            var lblPhuongThuc = new Label
            {
                Text = "Payment Method",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(161, 161, 170),
                AutoSize = true,
                Location = new Point(24, 415)
            };
            _cboPhuongThuc.SetBounds(24, 440, 250, 32);
            _cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboPhuongThuc.Font = new Font("Segoe UI", 10F);
            _cboPhuongThuc.Items.AddRange(new object[] { "Cash", "Bank Transfer", "Card" });
            _cboPhuongThuc.SelectedIndex = 0;
            _cboPhuongThuc.BackColor = Color.FromArgb(39, 39, 42);
            _cboPhuongThuc.ForeColor = Color.White;

            _lblTongTien.SetBounds(310, 432, 250, 42);
            _lblTongTien.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            _lblTongTien.ForeColor = Color.FromArgb(52, 211, 153);
            _lblTongTien.TextAlign = ContentAlignment.MiddleRight;

            _btnThanhToan.Text = "PAY NOW";
            _btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnThanhToan.BackColor = Color.FromArgb(225, 29, 72);
            _btnThanhToan.ForeColor = Color.White;
            _btnThanhToan.FlatStyle = FlatStyle.Flat;
            _btnThanhToan.FlatAppearance.BorderSize = 0;
            _btnThanhToan.SetBounds(570, 430, 166, 44);
            _btnThanhToan.Click += BtnThanhToan_Click;

            Controls.AddRange(new Control[] { topBar, title, _lblThongTin, _dgvVe, lblPhuongThuc, _cboPhuongThuc, _lblTongTien, _btnThanhToan });
        }

        private void NapDuLieu()
        {
            var lich = DataManager.DanhSachLichChieu.FirstOrDefault(x => x.MaLichChieu == _maLichChieu);
            if (lich == null)
            {
                _lblThongTin.Text = "Showtime not found.";
                _btnThanhToan.Enabled = false;
                return;
            }

            _lblThongTin.Text = $"Movie: {lich.TenPhim}    Room: {lich.TenPhong}\nShowtime: {lich.GioBatDau:HH:mm dd/MM/yyyy} - {lich.GioKetThuc:HH:mm}";
            _dgvVe.DataSource = _danhSachGhe.Select(g => new DongVeThanhToan
            {
                TenGhe = g.TenGhe,
                LoaiGhe = g.LoaiGhe,
                DonGia = ThanhToanService.TinhDonGia(_maLichChieu, g)
            }).ToList();

            if (_dgvVe.Columns[nameof(DongVeThanhToan.TenGhe)] != null)
                _dgvVe.Columns[nameof(DongVeThanhToan.TenGhe)]!.HeaderText = "Seat";
            if (_dgvVe.Columns[nameof(DongVeThanhToan.LoaiGhe)] != null)
                _dgvVe.Columns[nameof(DongVeThanhToan.LoaiGhe)]!.HeaderText = "Seat Type";
            if (_dgvVe.Columns[nameof(DongVeThanhToan.DonGia)] != null)
            {
                _dgvVe.Columns[nameof(DongVeThanhToan.DonGia)]!.HeaderText = "Unit Price";
                _dgvVe.Columns[nameof(DongVeThanhToan.DonGia)]!.DefaultCellStyle.Format = "N0' ₫'";
            }

            _lblTongTien.Text = $"Total: {_danhSachGhe.Sum(g => ThanhToanService.TinhDonGia(_maLichChieu, g)):N0} ₫";
            _btnThanhToan.Enabled = _danhSachGhe.Count > 0;
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            var total = _dgvVe.DataSource is List<DongVeThanhToan> rows ? rows.Sum(x => x.DonGia) : 0m;
            var confirm = MessageBox.Show(
                $"Confirm payment for {_danhSachGhe.Count} tickets, total amount {total:N0} ₫?",
                "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var result = ThanhToanService.ThanhToan(
                _maLichChieu,
                _maNhanVien,
                _danhSachGhe,
                _cboPhuongThuc.SelectedIndex switch { 0 => "Tiền mặt", 1 => "Chuyển khoản", 2 => "Thẻ", _ => "Tiền mặt" });
            if (!result.ThanhCong || result.GiaoDich == null)
            {
                MessageBox.Show(result.ThongBao, "Payment Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var lich = DataManager.DanhSachLichChieu.First(x => x.MaLichChieu == _maLichChieu);
            using var formHoaDon = new FormHoaDon(result.GiaoDich, lich, _danhSachGhe);
            formHoaDon.ShowDialog(this);
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    internal sealed class DongVeThanhToan
    {
        public string TenGhe { get; set; } = string.Empty;
        public string LoaiGhe { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
    }
}
