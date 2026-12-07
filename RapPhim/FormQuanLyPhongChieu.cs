using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    public partial class FormQuanLyPhongChieu : Form
    {
        private PhongChieu? _phongDangChon = null;
        private bool _dangCapNhatGiaoDien = false;
        private readonly ToolTip _seatToolTip = new();

        private static readonly string[] DanhSachLoaiPhong = new[]
        {
            "2D", "3D", "IMAX", "VIP", "4DX"
        };

        private static readonly string[] DanhSachTrangThai = new[]
        {
            "Active", "Maintenance"
        };

        public FormQuanLyPhongChieu()
        {
            InitializeComponent();
            ExitConfirmation.Attach(this);
            KhoiTaoGiaoDien();
            TaiDanhSachPhong();
        }

        private void KhoiTaoGiaoDien()
        {
            cboLoaiPhong.Items.AddRange(DanhSachLoaiPhong);
            cboLoaiPhong.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(DanhSachTrangThai);
            cboTrangThai.SelectedIndex = 0;

            dgvPhong.AutoGenerateColumns = false;
            dgvPhong.Columns.Clear();

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPhong",
                HeaderText = "ID",
                Width = 45,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenPhong",
                HeaderText = "Room Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 140
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoaiPhong",
                HeaderText = "Type",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoGhe",
                HeaderText = "Seats",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Status",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void dgvPhong_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPhong.Columns[e.ColumnIndex].Name == "colTrangThai" && e.Value is string raw)
            {
                e.Value = raw switch
                {
                    "Hoạt động" => "Active",
                    "Bảo trì" => "Maintenance",
                    _ => raw
                };
                e.FormattingApplied = true;
            }
        }

        private void TaiDanhSachPhong()
        {
            _dangCapNhatGiaoDien = true;

            var ds = DataManager.DanhSachPhongChieu.ToList();
            dgvPhong.DataSource = null;
            dgvPhong.DataSource = ds;

            lblTongPhong.Text = $"Total: {ds.Count} room(s) | Capacity: {ds.Sum(p => p.SoGhe)} seats";

            _dangCapNhatGiaoDien = false;

            if (ds.Count > 0)
            {
                dgvPhong.Rows[0].Selected = true;
                HienThiChiTietPhong(ds[0]);
            }
            else
            {
                XoaTrangForm();
            }
        }

        private void HienThiChiTietPhong(PhongChieu phong)
        {
            _phongDangChon = phong;

            txtTenPhong.Text = phong.TenPhong;
            nudSoHang.Value = Math.Max(1, Math.Min(26, phong.SoHang));
            nudSoCot.Value = Math.Max(1, Math.Min(30, phong.SoCot));

            int idxLoai = cboLoaiPhong.FindStringExact(phong.LoaiPhong);
            if (idxLoai >= 0) cboLoaiPhong.SelectedIndex = idxLoai;
            else cboLoaiPhong.Text = phong.LoaiPhong;

            string displayStatus = phong.TrangThai == "Bảo trì" ? "Maintenance" : "Active";
            int idxStatus = cboTrangThai.FindStringExact(displayStatus);
            cboTrangThai.SelectedIndex = idxStatus >= 0 ? idxStatus : 0;

            CapNhatTongGhe();

            btnLuu.Text = "💾 Update Room";
            btnXoa.Enabled = true;

            var danhSachGhe = GheService.LayDanhSachGheTheoPhong(phong.MaPhong);
            if (danhSachGhe.Count == 0)
            {
                danhSachGhe = GheService.TaoVaLuuGheChoPhong(phong.MaPhong, phong.SoHang, phong.SoCot);
            }
            VeSoDoGhe(danhSachGhe, phong.SoHang, phong.SoCot, choPhepTuongTac: true);
        }

        private void XoaTrangForm()
        {
            _phongDangChon = null;

            txtTenPhong.Text = $"Room {DataManager.DanhSachPhongChieu.Count + 1:00} - 2D";
            nudSoHang.Value = 8;
            nudSoCot.Value = 10;
            cboLoaiPhong.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;

            CapNhatTongGhe();

            btnLuu.Text = "💾 Save & Generate Seats";
            btnXoa.Enabled = false;

            VeXemTruocSoDoGhe((int)nudSoHang.Value, (int)nudSoCot.Value);
            txtTenPhong.Focus();
        }

        private void CapNhatTongGhe()
        {
            int hang = (int)nudSoHang.Value;
            int cot = (int)nudSoCot.Value;
            lblTongGheGiaTri.Text = $"{hang * cot} seats";
        }

        private void nudKichThuoc_ValueChanged(object? sender, EventArgs e)
        {
            CapNhatTongGhe();

            if (_phongDangChon == null)
            {
                VeXemTruocSoDoGhe((int)nudSoHang.Value, (int)nudSoCot.Value);
            }
        }

        private void dgvPhong_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dangCapNhatGiaoDien) return;

            if (dgvPhong.CurrentRow?.DataBoundItem is PhongChieu phong)
            {
                HienThiChiTietPhong(phong);
            }
        }

        private void btnThemMoi_Click(object? sender, EventArgs e)
        {
            dgvPhong.ClearSelection();
            XoaTrangForm();
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string tenPhong = txtTenPhong.Text.Trim();
            string loaiPhong = cboLoaiPhong.Text.Trim();
            string trangThai = cboTrangThai.Text.Trim();
            int soHang = (int)nudSoHang.Value;
            int soCot = (int)nudSoCot.Value;

            if (string.IsNullOrWhiteSpace(tenPhong))
            {
                MessageBox.Show("Please enter the room name!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return;
            }

            if (_phongDangChon == null)
            {
                var kq = PhongChieuService.Them(tenPhong, loaiPhong, soHang, soCot, trangThai);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhong();

                    var phongVuaTao = DataManager.DanhSachPhongChieu.LastOrDefault();
                    if (phongVuaTao != null)
                    {
                        for (int i = 0; i < dgvPhong.Rows.Count; i++)
                        {
                            if ((dgvPhong.Rows[i].DataBoundItem as PhongChieu)?.MaPhong == phongVuaTao.MaPhong)
                            {
                                dgvPhong.Rows[i].Selected = true;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(kq.ThongBao, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                bool doiKichThuoc = (_phongDangChon.SoHang != soHang || _phongDangChon.SoCot != soCot);
                bool taoLaiGhe = false;

                if (doiKichThuoc)
                {
                    var hoi = MessageBox.Show(
                        "Row/column dimensions changed. Do you want to regenerate all seats for this room?",
                        "Confirm Regenerate Seats",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    taoLaiGhe = (hoi == DialogResult.Yes);
                }

                var kq = PhongChieuService.CapNhat(_phongDangChon.MaPhong, tenPhong, loaiPhong, soHang, soCot, trangThai, taoLaiGhe);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int currentMa = _phongDangChon.MaPhong;
                    TaiDanhSachPhong();

                    for (int i = 0; i < dgvPhong.Rows.Count; i++)
                    {
                        if ((dgvPhong.Rows[i].DataBoundItem as PhongChieu)?.MaPhong == currentMa)
                        {
                            dgvPhong.Rows[i].Selected = true;
                            break;
                        }
                    }
                }
                else
                {
                    MessageBox.Show(kq.ThongBao, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_phongDangChon == null) return;

            var xacNhan = MessageBox.Show(
                $"Are you sure you want to delete room '{_phongDangChon.TenPhong}' and all of its seats?",
                "Confirm Delete Room",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            var kq = PhongChieuService.Xoa(_phongDangChon.MaPhong);
            if (kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhong();
            }
            else
            {
                MessageBox.Show(kq.ThongBao, "Cannot Delete Room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =====================================================
        // SEAT MATRIX VISUALIZATION
        // =====================================================

        private void VeXemTruocSoDoGhe(int soHang, int soCot)
        {
            var dsGiaLap = GheService.SinhDanhSachGhe(0, soHang, soCot);
            VeSoDoGhe(dsGiaLap, soHang, soCot, choPhepTuongTac: false);
        }

        private void VeSoDoGhe(List<Ghe> danhSachGhe, int soHang, int soCot, bool choPhepTuongTac)
        {
            pnlGheContainer.SuspendLayout();
            pnlGheContainer.Controls.Clear();

            if (danhSachGhe.Count == 0 || soHang <= 0 || soCot <= 0)
            {
                pnlGheContainer.ResumeLayout();
                return;
            }

            int gheWidth = 36;
            int gheHeight = 26;
            int khoangCach = 4;
            int leTrai = 15;
            int leTren = 15;

            var grouped = danhSachGhe.GroupBy(g => g.HangGhe).OrderBy(g => g.Key);

            int hangIndex = 0;
            foreach (var rowGroup in grouped)
            {
                int cotIndex = 0;
                foreach (var ghe in rowGroup.OrderBy(g => g.SoCot))
                {
                    var lblGhe = new Label
                    {
                        Text = ghe.TenGhe,
                        Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                        Size = new Size(gheWidth, gheHeight),
                        Location = new Point(leTrai + cotIndex * (gheWidth + khoangCach),
                                             leTren + hangIndex * (gheHeight + khoangCach)),
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                        Cursor = choPhepTuongTac ? Cursors.Hand : Cursors.Default
                    };

                    CapNhatMauGhe(lblGhe, ghe);

                    if (choPhepTuongTac)
                    {
                        lblGhe.Click += (_, _) =>
                        {
                            string nextStatus = ghe.TrangThai == "Trống" ? "Maintenance" : "Available";
                            var res = GheService.CapNhatTrangThaiGhe(ghe, nextStatus);
                            if (res.ThanhCong)
                            {
                                CapNhatMauGhe(lblGhe, ghe);
                            }
                            else
                            {
                                MessageBox.Show(res.ThongBao, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        };
                    }

                    pnlGheContainer.Controls.Add(lblGhe);
                    cotIndex++;
                }
                hangIndex++;
            }

            pnlGheContainer.ResumeLayout();
        }

        private void CapNhatMauGhe(Label lblGhe, Ghe ghe)
        {
            if (ghe.TrangThai == "Bảo trì")
            {
                lblGhe.BackColor = Color.FromArgb(69, 26, 26); // Muted Dark Red
                lblGhe.ForeColor = Color.FromArgb(248, 113, 113);
            }
            else if (ghe.LoaiGhe == "VIP")
            {
                lblGhe.BackColor = Color.FromArgb(180, 83, 9); // Amber Gold
                lblGhe.ForeColor = Color.White;
            }
            else if (ghe.LoaiGhe == "Đôi")
            {
                lblGhe.BackColor = Color.FromArgb(147, 51, 234); // Purple
                lblGhe.ForeColor = Color.White;
            }
            else
            {
                lblGhe.BackColor = Color.FromArgb(51, 65, 85); // Slate Gray
                lblGhe.ForeColor = Color.FromArgb(226, 232, 240);
            }

            string tierEn = ghe.LoaiGhe switch
            {
                "VIP" => "VIP",
                "Đôi" => "Couple",
                _ => "Standard"
            };
            string statusEn = ghe.TrangThai == "Bảo trì" ? "Maintenance" : "Available";

            _seatToolTip.SetToolTip(lblGhe,
                $"Seat: {ghe.TenGhe}\nType: {tierEn}\nSurcharge: {ghe.GiaPhuThu:N0} VND\nStatus: {statusEn}");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _seatToolTip.Dispose();
            base.OnFormClosing(e);
        }
    }
}
