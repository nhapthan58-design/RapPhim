using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    public partial class FormQuanLyPhim : Form
    {
        private Phim? _phimDangChon = null;
        private string _duongDanAnhMoi = string.Empty;
        private bool _dangCapNhatGiaoDien = false;

        private static readonly string[] DanhSachTheLoai = new[]
        {
            "Action", "Drama", "Comedy", "Animation",
            "Adventure", "Horror", "Sci-Fi", "Family", "History"
        };

        private static readonly string[] DanhSachTrangThai = new[]
        {
            "Now Showing", "Coming Soon", "Stopped"
        };

        public FormQuanLyPhim()
        {
            InitializeComponent();
            ExitConfirmation.Attach(this);
            KhoiTaoGiaoDien();
            DongBoTuSqlNeuCo();
            TaiDanhSachPhim();
        }

        private static void DongBoTuSqlNeuCo()
        {
            if (DataManager.PhimRepo is not SqlPhimRepository sqlRepo) return;
            try
            {
                var fullMovies = sqlRepo.LoadAll();
                if (fullMovies.Count > 0)
                {
                    DataManager.DanhSachPhim.Clear();
                    DataManager.DanhSachPhim.AddRange(fullMovies);
                }
            }
            catch { /* Fall back to cached catalog */ }
        }

        private void KhoiTaoGiaoDien()
        {
            cboTheLoai.Items.AddRange(DanhSachTheLoai);
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;

            cboLocTheLoai.Items.Add("-- All Genres --");
            cboLocTheLoai.Items.AddRange(DanhSachTheLoai);
            cboLocTheLoai.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(DanhSachTrangThai);
            cboTrangThai.SelectedIndex = 0;

            dgvPhim.AutoGenerateColumns = false;
            dgvPhim.CellFormatting += dgvPhim_CellFormatting;
            dgvPhim.Columns.Clear();

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaPhim",
                HeaderText = "ID",
                Width = 50,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenPhim",
                HeaderText = "Movie Title",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 160
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TheLoai",
                HeaderText = "Genre",
                Width = 105
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThoiLuong",
                HeaderText = "Duration",
                Width = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Format = "# min" }
            });

            dgvPhim.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TrangThai",
                HeaderText = "Status",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void dgvPhim_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPhim.Columns[e.ColumnIndex].DataPropertyName == "TrangThai" && e.Value is string status)
            {
                e.Value = status switch
                {
                    "Đang chiếu" => "Now Showing",
                    "Sắp chiếu" => "Coming Soon",
                    "Ngừng chiếu" => "Stopped",
                    _ => status
                };
                e.FormattingApplied = true;
            }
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

            lblTongSoPhim.Text = $"Total: {danhSach.Count} movie(s)";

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
            dtpNgayKhoiChieu.Value = phim.NgayKhoiChieu ?? DateTime.Today;

            int idxTheLoai = cboTheLoai.FindStringExact(phim.TheLoai);
            if (idxTheLoai >= 0) cboTheLoai.SelectedIndex = idxTheLoai;
            else cboTheLoai.Text = phim.TheLoai;

            int idxTrangThai = cboTrangThai.FindStringExact(phim.TrangThai);
            if (idxTrangThai >= 0) cboTrangThai.SelectedIndex = idxTrangThai;

            GiaiPhongAnhPoster();

            string? fullPath = PhimService.TimDuongDanPoster(phim.PosterPath);
            if (!string.IsNullOrEmpty(fullPath))
            {
                picPoster.Image = PhimService.DocAnhKhongKhoaFile(fullPath);
            }

            btnLuu.Text = "💾 Update Movie";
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
            dtpNgayKhoiChieu.Value = DateTime.Today;
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;

            GiaiPhongAnhPoster();

            btnLuu.Text = "💾 Save Movie";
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
                Title = "Select Movie Poster Image",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp|All Files (*.*)|*.*",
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
            DateTime ngayKhoiChieu = dtpNgayKhoiChieu.Value.Date;
            string moTa = txtMoTa.Text.Trim();
            string trangThai = cboTrangThai.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenPhim))
            {
                MessageBox.Show("Please enter the movie title!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhim.Focus();
                return;
            }

            if (_phimDangChon == null)
            {
                int nextId = DataManager.DanhSachPhim.Count == 0 ? 1 : DataManager.DanhSachPhim.Max(p => p.MaPhim) + 1;
                string posterLuu = string.Empty;

                if (!string.IsNullOrEmpty(_duongDanAnhMoi) && _duongDanAnhMoi != "REMOVE" && File.Exists(_duongDanAnhMoi))
                {
                    posterLuu = PhimService.LuuFilePoster(_duongDanAnhMoi, nextId);
                }

                var kq = PhimService.Them(tenPhim, thoiLuong, theLoai, daoDien, ngayKhoiChieu, posterLuu, moTa, trangThai);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    var moi = DataManager.DanhSachPhim.LastOrDefault();
                    TaiDanhSachPhim();

                    if (moi != null)
                    {
                        for (int i = 0; i < dgvPhim.Rows.Count; i++)
                        {
                            if ((dgvPhim.Rows[i].DataBoundItem as Phim)?.MaPhim == moi.MaPhim)
                            {
                                dgvPhim.Rows[i].Selected = true;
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
                                             ngayKhoiChieu, posterLuu, moTa, trangThai);
                if (kq.ThanhCong)
                {
                    MessageBox.Show(kq.ThongBao, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show(kq.ThongBao, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_phimDangChon == null) return;

            var xacNhan = MessageBox.Show(
                $"Are you sure you want to delete '{_phimDangChon.TenPhim}'?",
                "Confirm Delete Movie",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            var kq = PhimService.Xoa(_phimDangChon.MaPhim);
            if (kq.ThanhCong)
            {
                MessageBox.Show(kq.ThongBao, "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhim();
            }
            else
            {
                MessageBox.Show(kq.ThongBao, "Cannot Delete Movie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
