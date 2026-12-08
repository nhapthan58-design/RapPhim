using RapPhim.Data;
using RapPhim.Services;

namespace RapPhim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Load sample data on startup
            DataManager.TaoDuLieuMau();
        }

        private void btnQuanLyPhim_Click(object? sender, EventArgs e)
        {
            using var formPhim = new FormQuanLyPhim();
            formPhim.ShowDialog();
        }

        private void btnQuanLyPhong_Click(object? sender, EventArgs e)
        {
            using var formPhong = new FormQuanLyPhongChieu();
            formPhong.ShowDialog();
        }

        private void btnXepLich_Click(object? sender, EventArgs e)
        {
            using var formXepLich = new FormXepLich();
            formXepLich.ShowDialog();
        }

        private void btnDanhSach_Click(object? sender, EventArgs e)
        {
            using var formDanhSach = new FormDanhSachLich();
            formDanhSach.ShowDialog();
        }

        private void btnBanVe_Click(object? sender, EventArgs e)
        {
            // Use the authenticated employee ID so invoices are linked to the actual cashier.
            using var formBanVe = new FormBanVe(maNhanVien: PhienDangNhap.MaNhanVien);
            formBanVe.ShowDialog(this);
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Are you sure you want to exit the application?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
