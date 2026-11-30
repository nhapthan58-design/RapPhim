using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;

namespace RapPhim
{
    public partial class FormQuanLyPhim : Form
    {
        private Phim? _phimDangChon = null;
        private string _duongDanAnhMoi = string.Empty;
        private bool _dangCapNhatGiaoDien = false;

        private static readonly string[] DanhSachTheLoai = new[]
        {
            "Hành động", "Tâm lý", "Hài hước", "Hoạt hình",
            "Phiêu lưu", "Kinh dị", "Viễn tưởng", "Gia đình", "Lịch sử"
        };

        private static readonly string[] DanhSachTrangThai = new[]
        {
            "Đang chiếu", "Sắp chiếu", "Ngừng chiếu"
        };

        public FormQuanLyPhim()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            TaiDanhSachPhim();
        }

        private void KhoiTaoGiaoDien()
        {
            // Thiết lập ComboBox Thể loại
            cboTheLoai.Items.AddRange(DanhSachTheLoai);
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;

            // Bộ lọc Thể loại
            cboLocTheLoai.Items.Add("-- Tất cả thể loại --");
            cboLocTheLoai.Items.AddRange(DanhSachTheLoai);
            cboLocTheLoai.SelectedIndex = 0;

            // ComboBox Trạng thái
            cboTrangThai.Items.AddRange(DanhSachTrangThai);
            cboTrangThai.SelectedIndex = 0;

            // Cấu hình cột DataGridView
            dgvPhim.AutoGenerateColumns = false;
            dgvPhim.Columns.Clear();

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPhim",
                HeaderText = "Mã",
                Width = 50,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenPhim",
                HeaderText = "Tên phim",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 160
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TheLoai",
                HeaderText = "Thể loại",
                Width = 110
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThoiLuong",
                HeaderText = "Thời lượng",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Format = "# min" }
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void TaiDanhSachPhim()
        {
            _dangCapNhatGiaoDien = true;

            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            string theLoaiLoc = cboLocTheLoai.SelectedIndex > 0 ? cboLocTheLoai.SelectedItem?.ToString() ?? "" : "";

            var query = DataManager.DanhSachPhim.AsEnumerable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(p => p.TenPhim.ToLower().Contains(tuKhoa) ||
                                         p.DaoDien.ToLower().Contains(tuKhoa) ||
                                         p.TheLoai.ToLower().Contains(tuKhoa));
            }

            if (!string.IsNullOrEmpty(theLoaiLoc))
            {
                query = query.Where(p => p.TheLoai.Equals(theLoaiLoc, StringComparison.OrdinalIgnoreCase));
            }

            var danhSach = query.ToList();
            dgvPhim.DataSource = null;
            dgvPhim.DataSource = danhSach;

            lblTongSoPhim.Text = $"Tổng số: {danhSach.Count} bộ phim";

            _dangCapNhatGiaoDien = false;

            if (danhSach.Count > 0)
            {
                dgvPhim.Rows[0].Selected = true;
                HienThiChiTietPhim(danhSach[0]);
            }
            else
            {
                XoaTrangFormNhap();
            }
        }

        private void HienThiChiTietPhim(Phim phim)
        {
            _phimDangChon = phim;
            _duongDanAnhMoi = string.Empty;

            txtTenPhim.Text = phim.TenPhim;
            nudThoiLuong.Value = Math.Max(1, Math.Min(600, phim.ThoiLuong));
            txtDaoDien.Text = phim.DaoDien;
            txtMoTa.Text = phim.MoTa;

            // Thể loại
            int idxTheLoai = cboTheLoai.FindStringExact(phim.TheLoai);
            if (idxTheLoai >= 0) cboTheLoai.SelectedIndex = idxTheLoai;
            else cboTheLoai.Text = phim.TheLoai;

            // Trạng thái
            int idxTrangThai = cboTrangThai.FindStringExact(phim.TrangThai);
            if (idxTrangThai >= 0) cboTrangThai.SelectedIndex = idxTrangThai;

            // Hiển thị Poster (an toàn, không khóa file)
            GiaiPhongAnhPoster();

            if (!string.IsNullOrEmpty(phim.PosterPath))
            {
                // Kiểm tra đường dẫn tuyệt đối hoặc nằm trong thư mục Posters
                string fullPath = File.Exists(phim.PosterPath)
                    ? phim.PosterPath
                    : Path.Combine(PhimService.ThuMucPoster, phim.PosterPath);

                if (File.Exists(fullPath))
                {
                    picPoster.Image = PhimService.DocAnhKhongKhoaFile(fullPath);
                }
            }

            btnLuu.Text = "💾 Cập nhật";
            btnXoa.Enabled = true;
        }

        private void XoaTrangFormNhap()
        {
            _phimDangChon = null;
            _duongDanAnhMoi = string.Empty;

            txtTenPhim.Clear();
            nudThoiLuong.Value = 120;
            txtDaoDien.Clear();
            txtMoTa.Clear();
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;

            GiaiPhongAnhPoster();

            btnLuu.Text = "💾 Lưu phim";
            btnXoa.Enabled = false;
            txtTenPhim.Focus();
        }

        private void GiaiPhongAnhPoster()
        {
            if (picPoster.Image != null)
            {
                var cu = picPoster.Image;
                picPoster.Image = null;
                cu.Dispose();
            }
        }

        private void dgvPhim_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dangCapNhatGiaoDien) return;

            if (dgvPhim.CurrentRow?.DataBoundItem is Phim phim)
            {
                HienThiChiTietPhim(phim);
            }
        }

        private void btnThemMoi_Click(object? sender, EventArgs e)
        {
            dgvPhim.ClearSelection();
            XoaTrangFormNhap();
        }

        private void btnChonAnh_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn ảnh Poster cho phim",
                Filter = "File hình ảnh (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp|Tất cả các file (*.*)|*.*",
                CheckFileExists = true
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _duongDanAnhMoi = ofd.FileName;
                GiaiPhongAnhPoster();
                picPoster.Image = PhimService.DocAnhKhongKhoaFile(_duongDanAnhMoi);
            }
        }

        private void btnXoaAnh_Click(object? sender, EventArgs e)
        {
            _duongDanAnhMoi = "REMOVE";
            GiaiPhongAnhPoster();
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            string tenPhim = txtTenPhim.Text.Trim();
            int thoiLuong = (int)nudThoiLuong.Value;
            string theLoai = cboTheLoai.Text.Trim();
            string daoDien = txtDaoDien.Text.Trim();
            string moTa = txtMoTa.Text.Trim();
            string trangThai = cboTrangThai.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenPhim))
            {
                MessageBox.Show("Vui lòng nhập tên phim!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhim.Focus();
                return;
            }

            if (_phimDangChon == null)
            {
                // THÊM MỚI PHIM
                int nextId = DataManager.DanhSachPhim.Count == 0 ? 1 : DataManager.DanhSachPhim.Max(p => p.MaPhim) + 1;
                string posterLuu = string.Empty;

                if (!string.IsNullOrEmpty(_duongDanAnhMoi) && _duongDanAnhMoi != "REMOVE" && File.Exists(_duongDanAnhMoi))
                {
                    posterLuu = PhimService.LuuFilePoster(_duongDanAnhMoi, nextId);
                }

                var kq = PhimService.Them(tenPhim, thoiLuong, theLoai, daoDien, DateTime.Today, posterLuu, moTa, trangThai);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSachPhim();

                    // Chọn dòng vừa thêm
                    var moi = DataManager.DanhSachPhim.FirstOrDefault(p => p.MaPhim == nextId);
                    if (moi != null)
                    {
                        for (int i = 0; i < dgvPhim.Rows.Count; i++)
                        {
                            if ((dgvPhim.Rows[i].DataBoundItem as Phim)?.MaPhim == nextId)
                            {
                                dgvPhim.Rows[i].Selected = true;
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
                // CẬP NHẬT PHIM HIỆN TẠI
                string posterLuu = _phimDangChon.PosterPath;

                if (_duongDanAnhMoi == "REMOVE")
                {
                    posterLuu = string.Empty;
                }
                else if (!string.IsNullOrEmpty(_duongDanAnhMoi) && File.Exists(_duongDanAnhMoi))
                {
                    posterLuu = PhimService.LuuFilePoster(_duongDanAnhMoi, _phimDangChon.MaPhim);
                }

                var kq = PhimService.CapNhat(_phimDangChon.MaPhim, tenPhim, thoiLuong, theLoai, daoDien,
                                             _phimDangChon.NgayKhoiChieu, posterLuu, moTa, trangThai);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int currentMa = _phimDangChon.MaPhim;
                    TaiDanhSachPhim();

                    for (int i = 0; i < dgvPhim.Rows.Count; i++)
                    {
                        if ((dgvPhim.Rows[i].DataBoundItem as Phim)?.MaPhim == currentMa)
                        {
                            dgvPhim.Rows[i].Selected = true;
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
            if (_phimDangChon == null) return;

            var xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa bộ phim '{_phimDangChon.TenPhim}' khỏi hệ thống?",
                "Xác nhận xóa phim",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            var kq = PhimService.Xoa(_phimDangChon.MaPhim);
            if (kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao, "Đã xóa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhim();
            }
            else
            {
                // Báo lỗi ràng buộc toàn vẹn nếu phim có lịch chiếu
                MessageBox.Show(kq.ThongBao, "Không thể xóa phim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            TaiDanhSachPhim();
        }

        private void cboLocTheLoai_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_dangCapNhatGiaoDien)
            {
                TaiDanhSachPhim();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            GiaiPhongAnhPoster();
            base.OnFormClosing(e);
        }
    }
}
