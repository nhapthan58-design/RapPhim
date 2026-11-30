using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim
{
    public partial class FormQuanLyPhongChieu : Form
    {
        private PhongChieu? _phongDangChon = null;
        private bool _dangCapNhatGiaoDien = false;

        private static readonly string[] DanhSachLoaiPhong = new[]
        {
            "2D", "3D", "IMAX", "VIP", "4DX"
        };

        private static readonly string[] DanhSachTrangThai = new[]
        {
            "Hoạt động", "Bảo trì"
        };

        public FormQuanLyPhongChieu()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            TaiDanhSachPhong();
        }

        private void KhoiTaoGiaoDien()
        {
            cboLoaiPhong.Items.AddRange(DanhSachLoaiPhong);
            cboLoaiPhong.SelectedIndex = 0;

            // Cấu hình DataGridView Phòng
            dgvPhong.AutoGenerateColumns = false;
            dgvPhong.Columns.Clear();

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPhong",
                HeaderText = "Mã",
                Width = 45,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenPhong",
                HeaderText = "Tên phòng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 140
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoaiPhong",
                HeaderText = "Loại",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoGhe",
                HeaderText = "Số ghế",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void TaiDanhSachPhong()
        {
            _dangCapNhatGiaoDien = true;

            var ds = DataManager.DanhSachPhongChieu.ToList();
            dgvPhong.DataSource = null;
            dgvPhong.DataSource = ds;

            lblTongPhong.Text = $"Tổng số: {ds.Count} phòng chiếu | Tổng số ghế: {ds.Sum(p => p.SoGhe)} ghế";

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

            CapNhatTongGhe();

            btnLuu.Text = "💾 Cập nhật phòng";
            btnXoa.Enabled = true;

            // Nạp và vẽ danh sách ghế thực tế từ DataManager / CSDL
            var danhSachGhe = GheService.LayDanhSachGheTheoPhong(phong.MaPhong);
            if (danhSachGhe.Count == 0)
            {
                // Nếu chưa có ghế thì tự động sinh
                danhSachGhe = GheService.TaoVaLuuGheChoPhong(phong.MaPhong, phong.SoHang, phong.SoCot);
            }
            VeSoDoGhe(danhSachGhe, phong.SoHang, phong.SoCot);
        }

        private void XoaTrangForm()
        {
            _phongDangChon = null;

            txtTenPhong.Text = $"Phòng 0{DataManager.DanhSachPhongChieu.Count + 1} - 2D";
            nudSoHang.Value = 8;
            nudSoCot.Value = 10;
            cboLoaiPhong.SelectedIndex = 0;

            CapNhatTongGhe();

            btnLuu.Text = "💾 Lưu & Sinh ghế";
            btnXoa.Enabled = false;

            // Vẽ xem trước sơ đồ ghế giả lập khi tạo mới
            VeXemTruocSoDoGhe((int)nudSoHang.Value, (int)nudSoCot.Value);
            txtTenPhong.Focus();
        }

        private void CapNhatTongGhe()
        {
            int hang = (int)nudSoHang.Value;
            int cot = (int)nudSoCot.Value;
            lblTongGheGiaTri.Text = $"{hang * cot} ghế";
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
            int soHang = (int)nudSoHang.Value;
            int soCot = (int)nudSoCot.Value;

            if (string.IsNullOrWhiteSpace(tenPhong))
            {
                MessageBox.Show("Vui lòng nhập tên phòng chiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return;
            }

            if (_phongDangChon == null)
            {
                // THÊM PHÒNG MỚI & TỰ ĐỘNG SINH GHẾ
                var kq = PhongChieuService.Them(tenPhong, loaiPhong, soHang, soCot);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhong();

                    // Chọn phòng vừa tạo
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
                    MessageBox.Show(kq.ThongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // CẬP NHẬT PHÒNG
                bool doiKichThuoc = (_phongDangChon.SoHang != soHang || _phongDangChon.SoCot != soCot);
                bool taoLaiGhe = false;

                if (doiKichThuoc)
                {
                    var hoi = MessageBox.Show(
                        "Kích thước số hàng/số cột đã thay đổi. Bạn có muốn tự động sinh lại toàn bộ danh sách ghế cho phòng này không?",
                        "Xác nhận sinh lại ghế",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    taoLaiGhe = (hoi == DialogResult.Yes);
                }

                var kq = PhongChieuService.CapNhat(_phongDangChon.MaPhong, tenPhong, loaiPhong, soHang, soCot, _phongDangChon.TrangThai, taoLaiGhe);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show(kq.ThongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_phongDangChon == null) return;

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa phòng '{_phongDangChon.TenPhong}' cùng toàn bộ ghế của phòng này?",
                "Xác nhận xóa phòng chiếu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            var kq = PhongChieuService.Xoa(_phongDangChon.MaPhong);
            if (kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao, "Đã xóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhong();
            }
            else
            {
                MessageBox.Show(kq.ThongBao, "Không thể xóa phòng chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // =====================================================
        // TRỰC QUAN HÓA SƠ ĐỒ GHẾ
        // =====================================================

        private void VeXemTruocSoDoGhe(int soHang, int soCot)
        {
            var dsGiaLap = GheService.SinhDanhSachGhe(0, soHang, soCot);
            VeSoDoGhe(dsGiaLap, soHang, soCot);
        }

        private void VeSoDoGhe(List<Ghe> danhSachGhe, int soHang, int soCot)
        {
            pnlGheContainer.SuspendLayout();
            pnlGheContainer.Controls.Clear();

            if (danhSachGhe.Count == 0 || soHang <= 0 || soCot <= 0)
            {
                pnlGheContainer.ResumeLayout();
                return;
            }

            int gheWidth = 34;
            int gheHeight = 26;
            int khoangCach = 4;
            int leTrai = 15;
            int leTren = 15;

            // Nhóm ghế theo hàng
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
                        Cursor = Cursors.Hand
                    };

                    // Màu sắc theo loại ghế
                    if (ghe.LoaiGhe == "VIP")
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

                    // Tooltip
                    var tip = new ToolTip();
                    tip.SetToolTip(lblGhe, $"Ghế: {ghe.TenGhe}\nLoại: {ghe.LoaiGhe}\nPhụ thu: {ghe.GiaPhuThu:N0} đ\nTrạng thái: {ghe.TrangThai}");

                    pnlGheContainer.Controls.Add(lblGhe);
                    cotIndex++;
                }
                hangIndex++;
            }

            pnlGheContainer.ResumeLayout();
        }
    }
}
