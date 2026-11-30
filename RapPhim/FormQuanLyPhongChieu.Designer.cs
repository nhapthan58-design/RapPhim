namespace RapPhim
{
    partial class FormQuanLyPhongChieu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            panelTopBar = new Panel();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();

            panelLeft = new Panel();
            lblDanhSachPhong = new Label();
            dgvPhong = new DataGridView();
            lblTongPhong = new Label();

            panelRight = new Panel();
            lblThongTinPhong = new Label();

            lblTenPhong = new Label();
            txtTenPhong = new TextBox();

            lblLoaiPhong = new Label();
            cboLoaiPhong = new ComboBox();

            lblSoHang = new Label();
            nudSoHang = new NumericUpDown();

            lblSoCot = new Label();
            nudSoCot = new NumericUpDown();

            lblTongGhe = new Label();
            lblTongGheGiaTri = new Label();

            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();

            btnThemMoi = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnDong = new Button();

            panelSeatPreview = new Panel();
            lblSoDoTieuDe = new Label();
            panelLegend = new Panel();
            lblLegendThuong = new Label();
            lblLegendVIP = new Label();
            lblLegendDoi = new Label();
            pnlManHinhChieu = new Panel();
            lblManHinhChieu = new Label();
            pnlGheContainer = new Panel();

            SuspendLayout();
            panelHeader.SuspendLayout();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoCot).BeginInit();
            panelSeatPreview.SuspendLayout();
            panelLegend.SuspendLayout();
            pnlManHinhChieu.SuspendLayout();

            // =============================================
            // Top Accent Line
            // =============================================
            panelTopBar.BackColor = Color.FromArgb(225, 29, 72); // Cinema Crimson Red
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Height = 4;

            // =============================================
            // Header
            // =============================================
            panelHeader.BackColor = Color.FromArgb(24, 24, 28);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.Controls.Add(lblSubTitle);
            panelHeader.Controls.Add(lblTitle);

            lblTitle.Text = "🚪  QUẢN LÝ PHÒNG CHIẾU & SƠ ĐỒ GHẾ";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(244, 244, 245);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Size = new Size(600, 32);

            lblSubTitle.Text = "Thêm phòng chiếu, định nghĩa số hàng/cột ghế và tự động sinh ma trận ghế";
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.FromArgb(161, 161, 170);
            lblSubTitle.Location = new Point(22, 42);
            lblSubTitle.Size = new Size(600, 20);

            // =============================================
            // Left Panel (Grid Danh Sách Phòng)
            // =============================================
            panelLeft.BackColor = Color.FromArgb(20, 20, 24);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Width = 460;
            panelLeft.Padding = new Padding(15);
            panelLeft.Controls.Add(dgvPhong);
            panelLeft.Controls.Add(lblTongPhong);
            panelLeft.Controls.Add(lblDanhSachPhong);

            lblDanhSachPhong.Dock = DockStyle.Top;
            lblDanhSachPhong.Height = 35;
            lblDanhSachPhong.Text = "DANH SÁCH PHÒNG CHIẾU";
            lblDanhSachPhong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDanhSachPhong.ForeColor = Color.FromArgb(244, 244, 245);

            dgvPhong.Dock = DockStyle.Fill;
            dgvPhong.BackgroundColor = Color.FromArgb(24, 24, 28);
            dgvPhong.BorderStyle = BorderStyle.None;
            dgvPhong.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPhong.GridColor = Color.FromArgb(45, 45, 55);
            dgvPhong.RowHeadersVisible = false;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.MultiSelect = false;
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.ReadOnly = true;
            dgvPhong.RowTemplate.Height = 34;

            dataGridViewCellStyle1.BackColor = Color.FromArgb(32, 32, 38);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(225, 29, 72);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(32, 32, 38);
            dgvPhong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhong.ColumnHeadersHeight = 36;
            dgvPhong.EnableHeadersVisualStyles = false;

            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 24, 28);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(228, 228, 231);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(55, 30, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvPhong.DefaultCellStyle = dataGridViewCellStyle2;

            dgvPhong.SelectionChanged += dgvPhong_SelectionChanged;

            lblTongPhong.Dock = DockStyle.Bottom;
            lblTongPhong.Height = 30;
            lblTongPhong.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblTongPhong.ForeColor = Color.FromArgb(161, 161, 170);
            lblTongPhong.TextAlign = ContentAlignment.MiddleLeft;

            // =============================================
            // Right Panel (Form Input & Seat Preview)
            // =============================================
            panelRight.BackColor = Color.FromArgb(26, 26, 32);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Padding = new Padding(20);

            lblThongTinPhong.Text = "THÔNG TIN CẤU HÌNH PHÒNG";
            lblThongTinPhong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblThongTinPhong.ForeColor = Color.FromArgb(244, 244, 245);
            lblThongTinPhong.Location = new Point(20, 10);
            lblThongTinPhong.Size = new Size(350, 25);

            // Row 1: Tên phòng & Loại phòng
            lblTenPhong.Text = "Tên phòng (*):";
            lblTenPhong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenPhong.ForeColor = Color.FromArgb(212, 212, 216);
            lblTenPhong.Location = new Point(20, 40);
            lblTenPhong.Size = new Size(180, 18);

            txtTenPhong.Location = new Point(20, 60);
            txtTenPhong.Size = new Size(180, 26);
            txtTenPhong.Font = new Font("Segoe UI", 9.5F);
            txtTenPhong.BackColor = Color.FromArgb(39, 39, 42);
            txtTenPhong.ForeColor = Color.White;
            txtTenPhong.BorderStyle = BorderStyle.FixedSingle;

            lblLoaiPhong.Text = "Loại phòng:";
            lblLoaiPhong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoaiPhong.ForeColor = Color.FromArgb(212, 212, 216);
            lblLoaiPhong.Location = new Point(215, 40);
            lblLoaiPhong.Size = new Size(120, 18);

            cboLoaiPhong.Location = new Point(215, 60);
            cboLoaiPhong.Size = new Size(120, 26);
            cboLoaiPhong.Font = new Font("Segoe UI", 9.5F);
            cboLoaiPhong.BackColor = Color.FromArgb(39, 39, 42);
            cboLoaiPhong.ForeColor = Color.White;
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FlatStyle = FlatStyle.Flat;

            // Row 2: Số hàng, Số cột, Tổng số ghế
            lblSoHang.Text = "Số hàng (A-Z):";
            lblSoHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoHang.ForeColor = Color.FromArgb(212, 212, 216);
            lblSoHang.Location = new Point(350, 40);
            lblSoHang.Size = new Size(100, 18);

            nudSoHang.Location = new Point(350, 60);
            nudSoHang.Size = new Size(90, 26);
            nudSoHang.Font = new Font("Segoe UI", 9.5F);
            nudSoHang.BackColor = Color.FromArgb(39, 39, 42);
            nudSoHang.ForeColor = Color.White;
            nudSoHang.Minimum = 1;
            nudSoHang.Maximum = 26;
            nudSoHang.Value = 8;
            nudSoHang.ValueChanged += nudKichThuoc_ValueChanged;

            lblSoCot.Text = "Số cột/ghế:";
            lblSoCot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoCot.ForeColor = Color.FromArgb(212, 212, 216);
            lblSoCot.Location = new Point(455, 40);
            lblSoCot.Size = new Size(90, 18);

            nudSoCot.Location = new Point(455, 60);
            nudSoCot.Size = new Size(90, 26);
            nudSoCot.Font = new Font("Segoe UI", 9.5F);
            nudSoCot.BackColor = Color.FromArgb(39, 39, 42);
            nudSoCot.ForeColor = Color.White;
            nudSoCot.Minimum = 1;
            nudSoCot.Maximum = 30;
            nudSoCot.Value = 10;
            nudSoCot.ValueChanged += nudKichThuoc_ValueChanged;

            lblTongGhe.Text = "Tổng ghế:";
            lblTongGhe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongGhe.ForeColor = Color.FromArgb(212, 212, 216);
            lblTongGhe.Location = new Point(560, 40);
            lblTongGhe.Size = new Size(80, 18);

            lblTongGheGiaTri.Text = "80 ghế";
            lblTongGheGiaTri.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongGheGiaTri.ForeColor = Color.FromArgb(225, 29, 72);
            lblTongGheGiaTri.Location = new Point(560, 60);
            lblTongGheGiaTri.Size = new Size(90, 26);

            // Row 3: Buttons
            btnThemMoi.Text = "✨ Thêm mới";
            btnThemMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemMoi.BackColor = Color.FromArgb(39, 39, 42);
            btnThemMoi.ForeColor = Color.FromArgb(244, 244, 245);
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 80);
            btnThemMoi.Location = new Point(20, 100);
            btnThemMoi.Size = new Size(110, 32);
            btnThemMoi.Cursor = Cursors.Hand;
            btnThemMoi.Click += btnThemMoi_Click;

            btnLuu.Text = "💾 Lưu & Sinh ghế";
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.BackColor = Color.FromArgb(225, 29, 72);
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Location = new Point(140, 100);
            btnLuu.Size = new Size(150, 32);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.Click += btnLuu_Click;

            btnXoa.Text = "🗑️ Xóa phòng";
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.BackColor = Color.FromArgb(127, 29, 29);
            btnXoa.ForeColor = Color.FromArgb(254, 202, 202);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.Location = new Point(300, 100);
            btnXoa.Size = new Size(110, 32);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Click += btnXoa_Click;

            btnDong.Text = "Đóng";
            btnDong.Font = new Font("Segoe UI", 9F);
            btnDong.BackColor = Color.FromArgb(39, 39, 42);
            btnDong.ForeColor = Color.FromArgb(200, 200, 200);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Location = new Point(420, 100);
            btnDong.Size = new Size(90, 32);
            btnDong.Cursor = Cursors.Hand;
            btnDong.Click += (s, e) => Close();

            // =============================================
            // SEAT MATRIX PREVIEW (Trực quan hóa sơ đồ ghế)
            // =============================================
            panelSeatPreview.Location = new Point(20, 145);
            panelSeatPreview.Size = new Size(640, 420);
            panelSeatPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelSeatPreview.BackColor = Color.FromArgb(20, 20, 25);
            panelSeatPreview.BorderStyle = BorderStyle.FixedSingle;
            panelSeatPreview.Controls.Add(pnlGheContainer);
            panelSeatPreview.Controls.Add(pnlManHinhChieu);
            panelSeatPreview.Controls.Add(panelLegend);
            panelSeatPreview.Controls.Add(lblSoDoTieuDe);

            lblSoDoTieuDe.Dock = DockStyle.Top;
            lblSoDoTieuDe.Height = 28;
            lblSoDoTieuDe.Text = "  SƠ ĐỒ GHẾ NGỒI ĐƯỢC TỰ ĐỘNG SINH (TRỰC QUAN)";
            lblSoDoTieuDe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSoDoTieuDe.ForeColor = Color.FromArgb(225, 29, 72);
            lblSoDoTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // Legend
            panelLegend.Dock = DockStyle.Top;
            panelLegend.Height = 25;
            panelLegend.BackColor = Color.FromArgb(28, 28, 35);
            panelLegend.Controls.AddRange(new Control[] { lblLegendThuong, lblLegendVIP, lblLegendDoi });

            lblLegendThuong.Text = "■ Ghế thường (0đ)";
            lblLegendThuong.Font = new Font("Segoe UI", 8.5F);
            lblLegendThuong.ForeColor = Color.FromArgb(148, 163, 184);
            lblLegendThuong.Location = new Point(10, 3);
            lblLegendThuong.Size = new Size(130, 20);

            lblLegendVIP.Text = "■ Ghế VIP (+20.000đ)";
            lblLegendVIP.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendVIP.ForeColor = Color.FromArgb(245, 158, 11);
            lblLegendVIP.Location = new Point(150, 3);
            lblLegendVIP.Size = new Size(150, 20);

            lblLegendDoi.Text = "■ Ghế Đôi (+40.000đ)";
            lblLegendDoi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendDoi.ForeColor = Color.FromArgb(192, 132, 252);
            lblLegendDoi.Location = new Point(310, 3);
            lblLegendDoi.Size = new Size(150, 20);

            // Screen Bar
            pnlManHinhChieu.Dock = DockStyle.Top;
            pnlManHinhChieu.Height = 30;
            pnlManHinhChieu.BackColor = Color.Transparent;
            pnlManHinhChieu.Padding = new Padding(30, 4, 30, 4);
            pnlManHinhChieu.Controls.Add(lblManHinhChieu);

            lblManHinhChieu.Dock = DockStyle.Fill;
            lblManHinhChieu.BackColor = Color.FromArgb(51, 65, 85);
            lblManHinhChieu.Text = "——————   MÀN HÌNH CHIẾU (SCREEN)   ——————";
            lblManHinhChieu.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblManHinhChieu.ForeColor = Color.FromArgb(203, 213, 225);
            lblManHinhChieu.TextAlign = ContentAlignment.MiddleCenter;

            // Seat Matrix Container
            pnlGheContainer.Dock = DockStyle.Fill;
            pnlGheContainer.AutoScroll = true;
            pnlGheContainer.BackColor = Color.FromArgb(16, 16, 20);

            // Add all controls to Right Panel
            panelRight.Controls.AddRange(new Control[] {
                lblThongTinPhong,
                lblTenPhong, txtTenPhong,
                lblLoaiPhong, cboLoaiPhong,
                lblSoHang, nudSoHang,
                lblSoCot, nudSoCot,
                lblTongGhe, lblTongGheGiaTri,
                btnThemMoi, btnLuu, btnXoa, btnDong,
                panelSeatPreview
            });

            // Form Properties
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 650);
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Phòng chiếu & Tự động sinh sơ đồ ghế";
            MinimumSize = new Size(1000, 600);

            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Controls.Add(panelHeader);
            Controls.Add(panelTopBar);

            panelHeader.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoCot).EndInit();
            panelSeatPreview.ResumeLayout(false);
            panelLegend.ResumeLayout(false);
            pnlManHinhChieu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopBar;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubTitle;

        private Panel panelLeft;
        private Label lblDanhSachPhong;
        private DataGridView dgvPhong;
        private Label lblTongPhong;

        private Panel panelRight;
        private Label lblThongTinPhong;
        private Label lblTenPhong;
        private TextBox txtTenPhong;
        private Label lblLoaiPhong;
        private ComboBox cboLoaiPhong;
        private Label lblSoHang;
        private NumericUpDown nudSoHang;
        private Label lblSoCot;
        private NumericUpDown nudSoCot;
        private Label lblTongGhe;
        private Label lblTongGheGiaTri;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;

        private Button btnThemMoi;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnDong;

        private Panel panelSeatPreview;
        private Label lblSoDoTieuDe;
        private Panel panelLegend;
        private Label lblLegendThuong;
        private Label lblLegendVIP;
        private Label lblLegendDoi;
        private Panel pnlManHinhChieu;
        private Label lblManHinhChieu;
        private Panel pnlGheContainer;
    }
}
