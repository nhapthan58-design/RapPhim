namespace RapPhim
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelTopBar = new Panel();
            panelHeader = new Panel();
            lblTieuDe = new Label();
            lblSubTitle = new Label();

            panelCenter = new Panel();
            lblSectionQuanLy = new Label();
            btnQuanLyPhim = new Button();
            btnQuanLyPhong = new Button();

            lblSectionXepLich = new Label();
            btnXepLich = new Button();
            btnDanhSach = new Button();
            btnBanVe = new Button();

            btnThoat = new Button();
            lblFooter = new Label();

            SuspendLayout();
            panelHeader.SuspendLayout();
            panelCenter.SuspendLayout();

            // =============================================
            // panelTopBar - Cinema Red Accent Line
            // =============================================
            panelTopBar.BackColor = Color.FromArgb(225, 29, 72); // Cinema Crimson Red
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Height = 4;

            // =============================================
            // panelHeader - Deep Theater Charcoal
            // =============================================
            panelHeader.BackColor = Color.FromArgb(24, 24, 28);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 85;
            panelHeader.Controls.Add(lblSubTitle);
            panelHeader.Controls.Add(lblTieuDe);

            lblTieuDe.Text = "🎬  HỆ THỐNG QUẢN LÝ RẠP CHIẾU PHIM";
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(244, 244, 245);
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Height = 45;
            lblTieuDe.TextAlign = ContentAlignment.BottomCenter;

            lblSubTitle.Text = "Cinema Management System  •  Phiên bản 2.0";
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.FromArgb(161, 161, 170);
            lblSubTitle.Dock = DockStyle.Bottom;
            lblSubTitle.Height = 30;
            lblSubTitle.TextAlign = ContentAlignment.TopCenter;

            // =============================================
            // panelCenter - Card Container (Grid 2x2)
            // =============================================
            panelCenter.BackColor = Color.Transparent;
            panelCenter.Location = new Point(50, 105);
            panelCenter.Size = new Size(620, 420);
            panelCenter.Controls.AddRange(new Control[] {
                lblSectionQuanLy, btnQuanLyPhim, btnQuanLyPhong,
                lblSectionXepLich, btnXepLich, btnDanhSach, btnBanVe,
                btnThoat
            });

            // Section 1: System Administration (Movies & Rooms)
            lblSectionQuanLy.Text = "⚙️ SYSTEM ADMINISTRATION";
            lblSectionQuanLy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSectionQuanLy.ForeColor = Color.FromArgb(225, 29, 72);
            lblSectionQuanLy.Location = new Point(0, 0);
            lblSectionQuanLy.Size = new Size(620, 22);

            // btnQuanLyPhim
            btnQuanLyPhim.Text = "🎬   Manage Movies & Posters\n      Add, edit, delete movies & posters";
            btnQuanLyPhim.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyPhim.Padding = new Padding(15, 0, 0, 0);
            btnQuanLyPhim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyPhim.BackColor = Color.FromArgb(39, 39, 42);
            btnQuanLyPhim.ForeColor = Color.FromArgb(244, 244, 245);
            btnQuanLyPhim.FlatStyle = FlatStyle.Flat;
            btnQuanLyPhim.FlatAppearance.BorderColor = Color.FromArgb(63, 63, 70);
            btnQuanLyPhim.FlatAppearance.BorderSize = 1;
            btnQuanLyPhim.Location = new Point(0, 28);
            btnQuanLyPhim.Size = new Size(300, 68);
            btnQuanLyPhim.Cursor = Cursors.Hand;
            btnQuanLyPhim.Click += btnQuanLyPhim_Click;

            // btnQuanLyPhong
            btnQuanLyPhong.Text = "🚪   Manage Rooms & Seats\n      Configure rooms & auto-generate seats";
            btnQuanLyPhong.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyPhong.Padding = new Padding(15, 0, 0, 0);
            btnQuanLyPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyPhong.BackColor = Color.FromArgb(39, 39, 42);
            btnQuanLyPhong.ForeColor = Color.FromArgb(244, 244, 245);
            btnQuanLyPhong.FlatStyle = FlatStyle.Flat;
            btnQuanLyPhong.FlatAppearance.BorderColor = Color.FromArgb(63, 63, 70);
            btnQuanLyPhong.FlatAppearance.BorderSize = 1;
            btnQuanLyPhong.Location = new Point(320, 28);
            btnQuanLyPhong.Size = new Size(300, 68);
            btnQuanLyPhong.Cursor = Cursors.Hand;
            btnQuanLyPhong.Click += btnQuanLyPhong_Click;

            // Section 2: Lịch chiếu
            lblSectionXepLich.Text = "📅 LỊCH CHIẾU PHIM";
            lblSectionXepLich.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSectionXepLich.ForeColor = Color.FromArgb(225, 29, 72);
            lblSectionXepLich.Location = new Point(0, 115);
            lblSectionXepLich.Size = new Size(620, 22);

            // btnXepLich - Primary Cinema Red CTA
            btnXepLich.Text = "📅   Lên Lịch Chiếu Phim\n      Kiểm tra trùng phòng và giờ";
            btnXepLich.TextAlign = ContentAlignment.MiddleLeft;
            btnXepLich.Padding = new Padding(15, 0, 0, 0);
            btnXepLich.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXepLich.BackColor = Color.FromArgb(225, 29, 72); // Velvet Crimson
            btnXepLich.ForeColor = Color.White;
            btnXepLich.FlatStyle = FlatStyle.Flat;
            btnXepLich.FlatAppearance.BorderSize = 0;
            btnXepLich.Location = new Point(0, 143);
            btnXepLich.Size = new Size(300, 68);
            btnXepLich.Cursor = Cursors.Hand;
            btnXepLich.Click += btnXepLich_Click;

            // btnDanhSach - Modern Charcoal Card Button
            btnDanhSach.Text = "📋   Xem Danh Sách Lịch\n      Tra cứu, sửa, xóa suất chiếu";
            btnDanhSach.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhSach.Padding = new Padding(15, 0, 0, 0);
            btnDanhSach.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDanhSach.BackColor = Color.FromArgb(39, 39, 42);
            btnDanhSach.ForeColor = Color.FromArgb(244, 244, 245);
            btnDanhSach.FlatStyle = FlatStyle.Flat;
            btnDanhSach.FlatAppearance.BorderColor = Color.FromArgb(63, 63, 70);
            btnDanhSach.FlatAppearance.BorderSize = 1;
            btnDanhSach.Location = new Point(320, 143);
            btnDanhSach.Size = new Size(300, 68);
            btnDanhSach.Cursor = Cursors.Hand;
            btnDanhSach.Click += btnDanhSach_Click;

            // btnBanVe - Sales screen
            btnBanVe.Text = "🎟️   Bán Vé\n      Chọn phim, suất chiếu và ghế";
            btnBanVe.TextAlign = ContentAlignment.MiddleLeft;
            btnBanVe.Padding = new Padding(15, 0, 0, 0);
            btnBanVe.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBanVe.BackColor = Color.FromArgb(22, 101, 52);
            btnBanVe.ForeColor = Color.White;
            btnBanVe.FlatStyle = FlatStyle.Flat;
            btnBanVe.FlatAppearance.BorderSize = 0;
            btnBanVe.Location = new Point(160, 235);
            btnBanVe.Size = new Size(300, 58);
            btnBanVe.Cursor = Cursors.Hand;
            btnBanVe.Click += btnBanVe_Click;

            // btnThoat - Subtle Exit Button
            btnThoat.Text = "Thoát ứng dụng";
            btnThoat.Font = new Font("Segoe UI", 10F);
            btnThoat.BackColor = Color.FromArgb(24, 24, 28);
            btnThoat.ForeColor = Color.FromArgb(161, 161, 170);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(39, 39, 42);
            btnThoat.FlatAppearance.BorderSize = 1;
            btnThoat.Location = new Point(160, 310);
            btnThoat.Size = new Size(300, 42);
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.Click += btnThoat_Click;

            // =============================================
            // lblFooter
            // =============================================
            lblFooter.Text = "Cinema Management System  •  Hệ thống Quản lý Rạp chiếu phim";
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(113, 113, 122);
            lblFooter.Dock = DockStyle.Bottom;
            lblFooter.Height = 35;
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;

            // =============================================
            // Form1
            // =============================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 550);
            Controls.Add(panelHeader);
            Controls.Add(panelTopBar);
            Controls.Add(panelCenter);
            Controls.Add(lblFooter);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Rạp Chiếu Phim - Cinema Management";
            BackColor = Color.FromArgb(18, 18, 20); // Cinema Deep Black

            panelHeader.ResumeLayout(false);
            panelCenter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopBar;
        private Panel panelHeader;
        private Label lblTieuDe;
        private Label lblSubTitle;

        private Panel panelCenter;
        private Label lblSectionQuanLy;
        private Button btnQuanLyPhim;
        private Button btnQuanLyPhong;
        private Label lblSectionXepLich;
        private Button btnXepLich;
        private Button btnDanhSach;
        private Button btnBanVe;
        private Button btnThoat;

        private Label lblFooter;
    }
}
