using RapPhim.Data;
using RapPhim.Services;

namespace RapPhim
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
            lblCheDo.Text = CauHinhLuuTru.DangDungSql
                ? ""
                : "Demo mode (SQL Server not configured): admin/admin123, nhanvien1/123456";
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            string ten = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (ten == "" || matKhau == "")
            {
                MessageBox.Show("Please enter both username and password!", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var taiKhoan = XacThucService.DangNhap(ten, matKhau, out string loi);
                if (taiKhoan == null)
                {
                    MessageBox.Show(loi, "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                PhienDangNhap.DatNguoiDung(taiKhoan);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to the database.\nCheck %AppData%\\RapPhim\\connection.txt and the SQL Server service.\n\n" + ex.Message,
                    "Connection error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
