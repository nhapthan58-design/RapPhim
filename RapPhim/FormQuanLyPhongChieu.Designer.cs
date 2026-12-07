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

            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();

            lblSoHang = new Label();
            nudSoHang = new NumericUpDown();

            lblSoCot = new Label();
            nudSoCot = new NumericUpDown();

            lblTongGhe = new Label();
            lblTongGheGiaTri = new Label();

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
            lblLegendBaoTri = new Label();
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
            panelTopBar.BackColor = Color.FromArgb(225, 29, 72);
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

            lblTitle.Text = "🚪  SCREENING ROOM & SEAT LAYOUT MANAGEMENT";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(244, 244, 245);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Size = new Size(700, 32);

            lblSubTitle.Text = "Create rooms, define rows/columns, auto-generate seat matrix, or toggle seat maintenance";
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.FromArgb(161, 161, 170);
            lblSubTitle.Location = new Point(22, 42);
            lblSubTitle.Size = new Size(700, 20);

            // =============================================
            // Left Panel (Rooms DataGridView)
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
            lblDanhSachPhong.Text = "SCREENING ROOMS";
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
            dgvPhong.CellFormatting += dgvPhong_CellFormatting;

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

            lblThongTinPhong.Text = "ROOM CONFIGURATION";
            lblThongTinPhong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblThongTinPhong.ForeColor = Color.FromArgb(244, 244, 245);
            lblThongTinPhong.Location = new Point(20, 10);
            lblThongTinPhong.Size = new Size(350, 25);

            // Row 1: Room Name, Type, Status
            lblTenPhong.Text = "Room Name (*):";
            lblTenPhong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenPhong.ForeColor = Color.FromArgb(212, 212, 216);
            lblTenPhong.Location = new Point(20, 40);
            lblTenPhong.Size = new Size(210, 18);

            txtTenPhong.Location = new Point(20, 60);
            txtTenPhong.Size = new Size(210, 26);
            txtTenPhong.Font = new Font("Segoe UI", 9.5F);
            txtTenPhong.BackColor = Color.FromArgb(39, 39, 42);
            txtTenPhong.ForeColor = Color.White;
            txtTenPhong.BorderStyle = BorderStyle.FixedSingle;

            lblLoaiPhong.Text = "Room Type:";
            lblLoaiPhong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLoaiPhong.ForeColor = Color.FromArgb(212, 212, 216);
            lblLoaiPhong.Location = new Point(245, 40);
            lblLoaiPhong.Size = new Size(115, 18);

            cboLoaiPhong.Location = new Point(245, 60);
            cboLoaiPhong.Size = new Size(115, 26);
            cboLoaiPhong.Font = new Font("Segoe UI", 9.5F);
            cboLoaiPhong.BackColor = Color.FromArgb(39, 39, 42);
            cboLoaiPhong.ForeColor = Color.White;
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.FlatStyle = FlatStyle.Flat;

            lblTrangThai.Text = "Room Status:";
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(212, 212, 216);
            lblTrangThai.Location = new Point(375, 40);
            lblTrangThai.Size = new Size(135, 18);

            cboTrangThai.Location = new Point(375, 60);
            cboTrangThai.Size = new Size(135, 26);
            cboTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboTrangThai.BackColor = Color.FromArgb(39, 39, 42);
            cboTrangThai.ForeColor = Color.White;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;

            // Row 2: Rows, Columns, Total Seats
            lblSoHang.Text = "Rows (A-Z):";
            lblSoHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoHang.ForeColor = Color.FromArgb(212, 212, 216);
            lblSoHang.Location = new Point(20, 96);
            lblSoHang.Size = new Size(100, 18);

            nudSoHang.Location = new Point(20, 116);
            nudSoHang.Size = new Size(100, 26);
            nudSoHang.Font = new Font("Segoe UI", 9.5F);
            nudSoHang.BackColor = Color.FromArgb(39, 39, 42);
            nudSoHang.ForeColor = Color.White;
            nudSoHang.Minimum = 1;
            nudSoHang.Maximum = 26;
            nudSoHang.Value = 8;
            nudSoHang.ValueChanged += nudKichThuoc_ValueChanged;

            lblSoCot.Text = "Seats / Row:";
            lblSoCot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSoCot.ForeColor = Color.FromArgb(212, 212, 216);
            lblSoCot.Location = new Point(135, 96);
            lblSoCot.Size = new Size(100, 18);

            nudSoCot.Location = new Point(135, 116);
            nudSoCot.Size = new Size(100, 26);
            nudSoCot.Font = new Font("Segoe UI", 9.5F);
            nudSoCot.BackColor = Color.FromArgb(39, 39, 42);
            nudSoCot.ForeColor = Color.White;
            nudSoCot.Minimum = 1;
            nudSoCot.Maximum = 30;
            nudSoCot.Value = 10;
            nudSoCot.ValueChanged += nudKichThuoc_ValueChanged;

            lblTongGhe.Text = "Total Seats:";
            lblTongGhe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTongGhe.ForeColor = Color.FromArgb(212, 212, 216);
            lblTongGhe.Location = new Point(255, 96);
            lblTongGhe.Size = new Size(110, 18);

            lblTongGheGiaTri.Text = "80 seats";
            lblTongGheGiaTri.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongGheGiaTri.ForeColor = Color.FromArgb(225, 29, 72);
            lblTongGheGiaTri.Location = new Point(255, 115);
            lblTongGheGiaTri.Size = new Size(120, 26);

            // Row 3: Buttons
            btnThemMoi.Text = "✨ New Room";
            btnThemMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemMoi.BackColor = Color.FromArgb(39, 39, 42);
            btnThemMoi.ForeColor = Color.FromArgb(244, 244, 245);
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 80);
            btnThemMoi.Location = new Point(20, 152);
            btnThemMoi.Size = new Size(120, 32);
            btnThemMoi.Cursor = Cursors.Hand;
            btnThemMoi.Click += btnThemMoi_Click;

            btnLuu.Text = "💾 Save & Generate Seats";
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.BackColor = Color.FromArgb(225, 29, 72);
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Location = new Point(150, 152);
            btnLuu.Size = new Size(185, 32);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.Click += btnLuu_Click;

            btnXoa.Text = "🗑️ Delete Room";
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.BackColor = Color.FromArgb(127, 29, 29);
            btnXoa.ForeColor = Color.FromArgb(254, 202, 202);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.Location = new Point(345, 152);
            btnXoa.Size = new Size(125, 32);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Click += btnXoa_Click;

            btnDong.Text = "Close";
            btnDong.Font = new Font("Segoe UI", 9F);
            btnDong.BackColor = Color.FromArgb(39, 39, 42);
            btnDong.ForeColor = Color.FromArgb(200, 200, 200);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Location = new Point(480, 152);
            btnDong.Size = new Size(90, 32);
            btnDong.Cursor = Cursors.Hand;
            btnDong.Click += (s, e) => Close();

            // =============================================
            // SEAT MATRIX PREVIEW
            // =============================================
            panelSeatPreview.Location = new Point(20, 196);
            panelSeatPreview.Size = new Size(650, 395);
            panelSeatPreview.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelSeatPreview.BackColor = Color.FromArgb(20, 20, 25);
            panelSeatPreview.BorderStyle = BorderStyle.FixedSingle;
            panelSeatPreview.Controls.Add(pnlGheContainer);
            panelSeatPreview.Controls.Add(pnlManHinhChieu);
            panelSeatPreview.Controls.Add(panelLegend);
            panelSeatPreview.Controls.Add(lblSoDoTieuDe);

            lblSoDoTieuDe.Dock = DockStyle.Top;
            lblSoDoTieuDe.Height = 28;
            lblSoDoTieuDe.Text = "  AUTO-GENERATED SEAT MATRIX (Click a saved seat to toggle Maintenance)";
            lblSoDoTieuDe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSoDoTieuDe.ForeColor = Color.FromArgb(225, 29, 72);
            lblSoDoTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // Legend
            panelLegend.Dock = DockStyle.Top;
            panelLegend.Height = 26;
            panelLegend.BackColor = Color.FromArgb(28, 28, 35);
            panelLegend.Controls.AddRange(new Control[] { lblLegendThuong, lblLegendVIP, lblLegendDoi, lblLegendBaoTri });

            lblLegendThuong.Text = "■ Standard (0)";
            lblLegendThuong.Font = new Font("Segoe UI", 8.5F);
            lblLegendThuong.ForeColor = Color.FromArgb(148, 163, 184);
            lblLegendThuong.Location = new Point(10, 4);
            lblLegendThuong.Size = new Size(105, 20);

            lblLegendVIP.Text = "■ VIP (+20,000)";
            lblLegendVIP.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendVIP.ForeColor = Color.FromArgb(245, 158, 11);
            lblLegendVIP.Location = new Point(120, 4);
            lblLegendVIP.Size = new Size(115, 20);

            lblLegendDoi.Text = "■ Couple (+40,000)";
            lblLegendDoi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendDoi.ForeColor = Color.FromArgb(192, 132, 252);
            lblLegendDoi.Location = new Point(240, 4);
            lblLegendDoi.Size = new Size(135, 20);

            lblLegendBaoTri.Text = "■ Maintenance";
            lblLegendBaoTri.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendBaoTri.ForeColor = Color.FromArgb(248, 113, 113);
            lblLegendBaoTri.Location = new Point(380, 4);
            lblLegendBaoTri.Size = new Size(120, 20);

            // Screen Bar
            pnlManHinhChieu.Dock = DockStyle.Top;
            pnlManHinhChieu.Height = 30;
            pnlManHinhChieu.BackColor = Color.Transparent;
            pnlManHinhChieu.Padding = new Padding(30, 4, 30, 4);
            pnlManHinhChieu.Controls.Add(lblManHinhChieu);

            lblManHinhChieu.Dock = DockStyle.Fill;
            lblManHinhChieu.BackColor = Color.FromArgb(51, 65, 85);
            lblManHinhChieu.Text = "——————   SCREEN   ——————";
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
                lblTrangThai, cboTrangThai,
                lblSoHang, nudSoHang,
                lblSoCot, nudSoCot,
                lblTongGhe, lblTongGheGiaTri,
                btnThemMoi, btnLuu, btnXoa, btnDong,
                panelSeatPreview
            });

            // Form Properties
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 680);
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Screening Room & Seat Management";
            MinimumSize = new Size(1020, 620);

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
        private Label lblLegendBaoTri;
        private Panel pnlManHinhChieu;
        private Label lblManHinhChieu;
        private Panel pnlGheContainer;
    }
}
