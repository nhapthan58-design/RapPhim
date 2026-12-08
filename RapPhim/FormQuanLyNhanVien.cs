using RapPhim.Data;
using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim
{
    /// <summary>Employee management (Managers only): add, edit, delete, change password, lock/unlock accounts.</summary>
    public partial class FormQuanLyNhanVien : Form
    {
        private NhanVienRepository? _repo;
        private TaiKhoan? _dangChon;

        public FormQuanLyNhanVien()
        {
            InitializeComponent();
            dgvNhanVien.CellFormatting += dgvNhanVien_CellFormatting;
            ExitConfirmation.Attach(this);
        }

        private void FormQuanLyNhanVien_Load(object? sender, EventArgs e)
        {
            if (!PhienDangNhap.LaQuanLy)
            {
                MessageBox.Show("This function is for Managers only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(() => ExitConfirmation.CloseWithoutConfirm(this));
                return;
            }

            string? conn = CauHinhLuuTru.LayConnectionString();
            if (string.IsNullOrWhiteSpace(conn))
            {
                MessageBox.Show(
                    "SQL Server must be configured (file %AppData%\\RapPhim\\connection.txt) to manage employees.",
                    "No database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BeginInvoke(() => ExitConfirmation.CloseWithoutConfirm(this));
                return;
            }

            _repo = new NhanVienRepository(conn);
            TaiLai();
            LamMoiONhap();
        }

        // ---------- Helpers ----------
        private void TaiLai()
        {
            try
            {
                dgvNhanVien.DataSource = _repo!.LayTatCa();
                DatTieuDeCot("MaNhanVien", "Emp. ID");
                DatTieuDeCot("TenDangNhap", "Username");
                DatTieuDeCot("HoTen", "Full name");
                DatTieuDeCot("SoDienThoai", "Phone");
                DatTieuDeCot("Email", "Email");
                DatTieuDeCot("VaiTro", "Role");
                DatTieuDeCot("TrangThai", "Status");
                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employee list: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            string column = dgvNhanVien.Columns[e.ColumnIndex].DataPropertyName;
            if (e.Value is string value)
            {
                if (column == "VaiTro")
                    e.Value = value == "QuanLy" ? "Manager" : value == "NhanVien" ? "Employee" : value;
                else if (column == "TrangThai")
                    e.Value = value == "HoatDong" ? "Active" : value == "Khoa" ? "Locked" : value;
                e.FormattingApplied = true;
            }
        }

        private void DatTieuDeCot(string ten, string tieuDe)
        {
            if (dgvNhanVien.Columns[ten] != null) dgvNhanVien.Columns[ten]!.HeaderText = tieuDe;
        }

        private void LamMoiONhap()
        {
            _dangChon = null;
            txtMa.Clear();
            txtTenDangNhap.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            cboVaiTro.SelectedIndex = 1;      // NhanVien
            cboTrangThai.SelectedIndex = 0;   // HoatDong
            txtTenDangNhap.ReadOnly = false;
        }

        private TaiKhoan DocTuONhap()
        {
            return new TaiKhoan
            {
                MaNhanVien = _dangChon?.MaNhanVien ?? 0,
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                VaiTro = cboVaiTro.SelectedIndex == 0 ? "QuanLy" : "NhanVien",
                TrangThai = cboTrangThai.SelectedIndex == 0 ? "HoatDong" : "Khoa"
            };
        }

        private static bool LaQuanLyDangHoatDong(TaiKhoan tk) =>
            string.Equals(tk.VaiTro, PhienDangNhap.VAI_TRO_QUAN_LY, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(tk.TrangThai, PhienDangNhap.TRANG_THAI_HOAT_DONG, StringComparison.OrdinalIgnoreCase);

        private void Bao(string noiDung, MessageBoxIcon icon = MessageBoxIcon.Warning) =>
            MessageBox.Show(noiDung, "Notice", MessageBoxButtons.OK, icon);

        // ---------- Row selection ----------
        private void dgvNhanVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvNhanVien.Rows[e.RowIndex].DataBoundItem is not TaiKhoan tk) return;

            _dangChon = tk;
            txtMa.Text = tk.MaNhanVien.ToString();
            txtTenDangNhap.Text = tk.TenDangNhap;
            txtHoTen.Text = tk.HoTen;
            txtSoDienThoai.Text = tk.SoDienThoai ?? "";
            txtEmail.Text = tk.Email ?? "";
            cboVaiTro.SelectedIndex = tk.VaiTro == "QuanLy" ? 0 : 1;
            cboTrangThai.SelectedIndex = tk.TrangThai == "HoatDong" ? 0 : 1;
            txtMatKhau.Clear();
            txtTenDangNhap.ReadOnly = true;   // the username cannot be changed when editing
        }

        // ---------- Add ----------
        private void btnThem_Click(object? sender, EventArgs e)
        {
            var tk = DocTuONhap();
            if (tk.TenDangNhap == "" || tk.HoTen == "" || txtMatKhau.Text == "")
            {
                Bao("Please fill in Username, Full name and Password!");
                return;
            }
            if (txtMatKhau.Text.Length < 6)
            {
                Bao("The password must be at least 6 characters long!");
                return;
            }

            try
            {
                if (_repo!.TonTaiTenDangNhap(tk.TenDangNhap))
                {
                    Bao("This username already exists!");
                    return;
                }
                _repo.Them(tk, MatKhauHelper.Bam(txtMatKhau.Text));
                Bao("Employee added successfully!", MessageBoxIcon.Information);
                TaiLai();
                LamMoiONhap();
            }
            catch (Exception ex)
            {
                Bao("Error while adding: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ---------- Edit ----------
        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (_dangChon == null) { Bao("Please select the employee to edit!"); return; }

            var moi = DocTuONhap();
            if (moi.HoTen == "") { Bao("Full name cannot be empty!"); return; }

            try
            {
                // Do not allow demoting or locking yourself.
                if (_dangChon.MaNhanVien == PhienDangNhap.MaNhanVien && !LaQuanLyDangHoatDong(moi))
                {
                    Bao("You cannot demote or lock the account you are logged in with!");
                    return;
                }
                // At least one active Manager must always remain.
                if (LaQuanLyDangHoatDong(_dangChon) && !LaQuanLyDangHoatDong(moi) &&
                    _repo!.DemQuanLyHoatDongKhac(_dangChon.MaNhanVien) == 0)
                {
                    Bao("The system must keep at least one active Manager!");
                    return;
                }

                _repo!.Sua(moi);
                Bao("Updated successfully!", MessageBoxIcon.Information);
                TaiLai();
                LamMoiONhap();
            }
            catch (Exception ex)
            {
                Bao("Error while updating: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ---------- Delete ----------
        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_dangChon == null) { Bao("Please select the employee to delete!"); return; }

            if (_dangChon.MaNhanVien == PhienDangNhap.MaNhanVien)
            {
                Bao("You cannot delete the account you are logged in with!");
                return;
            }

            try
            {
                if (LaQuanLyDangHoatDong(_dangChon) && _repo!.DemQuanLyHoatDongKhac(_dangChon.MaNhanVien) == 0)
                {
                    Bao("The system must keep at least one active Manager!");
                    return;
                }

                if (MessageBox.Show($"Delete employee \"{_dangChon.HoTen}\"?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

                if (_repo!.Xoa(_dangChon.MaNhanVien))
                {
                    Bao("Employee deleted.", MessageBoxIcon.Information);
                    TaiLai();
                    LamMoiONhap();
                }
                else
                {
                    Bao("This employee already has invoices and cannot be deleted.\n" +
                        "Set Status to \"Khoa\" and click Edit to disable the account instead.");
                }
            }
            catch (Exception ex)
            {
                Bao("Error while deleting: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        // ---------- Change / reset password ----------
        private void btnDatLaiMatKhau_Click(object? sender, EventArgs e)
        {
            if (_dangChon == null) { Bao("Please select the employee whose password you want to change!"); return; }
            if (txtMatKhau.Text == "") { Bao("Enter the new password in the Password box!"); return; }
            if (txtMatKhau.Text.Length < 6) { Bao("The password must be at least 6 characters long!"); return; }

            try
            {
                _repo!.CapNhatMatKhau(_dangChon.MaNhanVien, MatKhauHelper.Bam(txtMatKhau.Text));
                Bao("Password changed successfully!", MessageBoxIcon.Information);
                txtMatKhau.Clear();
            }
            catch (Exception ex)
            {
                Bao("Error while changing password: " + ex.Message, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiONhap();
            dgvNhanVien.ClearSelection();
        }
    }
}
