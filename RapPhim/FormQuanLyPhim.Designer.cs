namespace RapPhim
{
    partial class FormQuanLyPhim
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
            panelSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTheLoai = new Label();
            cboLocTheLoai = new ComboBox();
            dgvPhim = new DataGridView();
            lblTongSoPhim = new Label();

            panelRight = new Panel();
            lblGroupChiTiet = new Label();
            picPoster = new PictureBox();
            btnChonAnh = new Button();
            btnXoaAnh = new Button();

            lblTenPhim = new Label();
            txtTenPhim = new TextBox();

            lblTheLoai = new Label();
            cboTheLoai = new ComboBox();

            lblThoiLuong = new Label();
            nudThoiLuong = new NumericUpDown();

            lblDaoDien = new Label();
            txtDaoDien = new TextBox();

            lblNgayKhoiChieu = new Label();
            dtpNgayKhoiChieu = new DateTimePicker();

            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();

            lblMoTa = new Label();
            txtMoTa = new TextBox();

            panelButtons = new Panel();
            btnThemMoi = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnDong = new Button();

            SuspendLayout();
            panelHeader.SuspendLayout();
            panelLeft.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).BeginInit();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudThoiLuong).BeginInit();
            panelButtons.SuspendLayout();

            // =============================================
            // Top Accent Bar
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

            lblTitle.Text = "🎬  MOVIE CATALOG MANAGEMENT";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(244, 244, 245);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Size = new Size(560, 32);

            lblSubTitle.Text = "Add, update, delete movies and manage movie poster images";
            lblSubTitle.Font = new Font("Segoe UI", 9.5F);
            lblSubTitle.ForeColor = Color.FromArgb(161, 161, 170);
            lblSubTitle.Location = new Point(22, 42);
            lblSubTitle.Size = new Size(560, 20);

            // =============================================
            // Left Panel (Grid + Search)
            // =============================================
            panelLeft.BackColor = Color.FromArgb(20, 20, 24);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Width = 620;
            panelLeft.Padding = new Padding(15);
            panelLeft.Controls.Add(dgvPhim);
            panelLeft.Controls.Add(lblTongSoPhim);
            panelLeft.Controls.Add(panelSearch);

            // Search Bar
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 55;
            panelSearch.BackColor = Color.FromArgb(28, 28, 34);
            panelSearch.Padding = new Padding(8);
            panelSearch.Controls.AddRange(new Control[] { lblTimKiem, txtTimKiem, lblLocTheLoai, cboLocTheLoai });

            lblTimKiem.Text = "🔍 Search:";
            lblTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTimKiem.ForeColor = Color.FromArgb(212, 212, 216);
            lblTimKiem.Location = new Point(10, 16);
            lblTimKiem.Size = new Size(68, 22);

            txtTimKiem.Location = new Point(80, 14);
            txtTimKiem.Size = new Size(225, 26);
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.BackColor = Color.FromArgb(39, 39, 42);
            txtTimKiem.ForeColor = Color.White;
            txtTimKiem.BorderStyle = BorderStyle.FixedSingle;
            txtTimKiem.PlaceholderText = "Title, director, genre...";
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            lblLocTheLoai.Text = "Genre:";
            lblLocTheLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLocTheLoai.ForeColor = Color.FromArgb(212, 212, 216);
            lblLocTheLoai.Location = new Point(320, 16);
            lblLocTheLoai.Size = new Size(52, 22);

            cboLocTheLoai.Location = new Point(375, 14);
            cboLocTheLoai.Size = new Size(200, 26);
            cboLocTheLoai.Font = new Font("Segoe UI", 9.5F);
            cboLocTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTheLoai.BackColor = Color.FromArgb(39, 39, 42);
            cboLocTheLoai.ForeColor = Color.White;
            cboLocTheLoai.FlatStyle = FlatStyle.Flat;
            cboLocTheLoai.SelectedIndexChanged += cboLocTheLoai_SelectedIndexChanged;

            // DataGridView Phim
            dgvPhim.Dock = DockStyle.Fill;
            dgvPhim.BackgroundColor = Color.FromArgb(24, 24, 28);
            dgvPhim.BorderStyle = BorderStyle.None;
            dgvPhim.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPhim.GridColor = Color.FromArgb(45, 45, 55);
            dgvPhim.RowHeadersVisible = false;
            dgvPhim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhim.MultiSelect = false;
            dgvPhim.AllowUserToAddRows = false;
            dgvPhim.AllowUserToDeleteRows = false;
            dgvPhim.ReadOnly = true;
            dgvPhim.RowTemplate.Height = 34;

            dataGridViewCellStyle1.BackColor = Color.FromArgb(32, 32, 38);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(225, 29, 72);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(32, 32, 38);
            dgvPhim.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhim.ColumnHeadersHeight = 36;
            dgvPhim.EnableHeadersVisualStyles = false;

            dataGridViewCellStyle2.BackColor = Color.FromArgb(24, 24, 28);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(228, 228, 231);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(55, 30, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvPhim.DefaultCellStyle = dataGridViewCellStyle2;

            dgvPhim.SelectionChanged += dgvPhim_SelectionChanged;

            lblTongSoPhim.Dock = DockStyle.Bottom;
            lblTongSoPhim.Height = 30;
            lblTongSoPhim.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblTongSoPhim.ForeColor = Color.FromArgb(161, 161, 170);
            lblTongSoPhim.TextAlign = ContentAlignment.MiddleLeft;

            // =============================================
            // Right Panel (Detail, Poster, Input & Buttons)
            // =============================================
            panelRight.BackColor = Color.FromArgb(26, 26, 32);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Padding = new Padding(20);
            panelRight.AutoScroll = true;

            lblGroupChiTiet.Text = "MOVIE DETAILS";
            lblGroupChiTiet.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGroupChiTiet.ForeColor = Color.FromArgb(244, 244, 245);
            lblGroupChiTiet.Location = new Point(20, 15);
            lblGroupChiTiet.Size = new Size(380, 25);

            // PictureBox Poster
            picPoster.Location = new Point(25, 50);
            picPoster.Size = new Size(130, 175);
            picPoster.SizeMode = PictureBoxSizeMode.Zoom;
            picPoster.BackColor = Color.FromArgb(39, 39, 46);
            picPoster.BorderStyle = BorderStyle.FixedSingle;

            btnChonAnh.Text = "📁 Select Poster";
            btnChonAnh.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnChonAnh.BackColor = Color.FromArgb(50, 50, 60);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.FlatAppearance.BorderSize = 0;
            btnChonAnh.Location = new Point(25, 232);
            btnChonAnh.Size = new Size(130, 28);
            btnChonAnh.Cursor = Cursors.Hand;
            btnChonAnh.Click += btnChonAnh_Click;

            btnXoaAnh.Text = "✖ Clear Poster";
            btnXoaAnh.Font = new Font("Segoe UI", 8F);
            btnXoaAnh.BackColor = Color.FromArgb(39, 39, 42);
            btnXoaAnh.ForeColor = Color.FromArgb(200, 150, 150);
            btnXoaAnh.FlatStyle = FlatStyle.Flat;
            btnXoaAnh.FlatAppearance.BorderSize = 0;
            btnXoaAnh.Location = new Point(25, 265);
            btnXoaAnh.Size = new Size(130, 24);
            btnXoaAnh.Cursor = Cursors.Hand;
            btnXoaAnh.Click += btnXoaAnh_Click;

            // Fields (on the right of Poster)
            int leftFields = 175;
            int rightWidth = 245;

            lblTenPhim.Text = "Movie Title (*):";
            lblTenPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTenPhim.ForeColor = Color.FromArgb(212, 212, 216);
            lblTenPhim.Location = new Point(leftFields, 48);
            lblTenPhim.Size = new Size(rightWidth, 18);

            txtTenPhim.Location = new Point(leftFields, 68);
            txtTenPhim.Size = new Size(rightWidth, 26);
            txtTenPhim.Font = new Font("Segoe UI", 9.5F);
            txtTenPhim.BackColor = Color.FromArgb(39, 39, 42);
            txtTenPhim.ForeColor = Color.White;
            txtTenPhim.BorderStyle = BorderStyle.FixedSingle;

            lblTheLoai.Text = "Genre:";
            lblTheLoai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTheLoai.ForeColor = Color.FromArgb(212, 212, 216);
            lblTheLoai.Location = new Point(leftFields, 100);
            lblTheLoai.Size = new Size(rightWidth, 18);

            cboTheLoai.Location = new Point(leftFields, 120);
            cboTheLoai.Size = new Size(rightWidth, 26);
            cboTheLoai.Font = new Font("Segoe UI", 9.5F);
            cboTheLoai.BackColor = Color.FromArgb(39, 39, 42);
            cboTheLoai.ForeColor = Color.White;
            cboTheLoai.FlatStyle = FlatStyle.Flat;

            lblThoiLuong.Text = "Duration (minutes) (*):";
            lblThoiLuong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblThoiLuong.ForeColor = Color.FromArgb(212, 212, 216);
            lblThoiLuong.Location = new Point(leftFields, 152);
            lblThoiLuong.Size = new Size(rightWidth, 18);

            nudThoiLuong.Location = new Point(leftFields, 172);
            nudThoiLuong.Size = new Size(rightWidth, 26);
            nudThoiLuong.Font = new Font("Segoe UI", 9.5F);
            nudThoiLuong.BackColor = Color.FromArgb(39, 39, 42);
            nudThoiLuong.ForeColor = Color.White;
            nudThoiLuong.Minimum = 1;
            nudThoiLuong.Maximum = 600;
            nudThoiLuong.Value = 120;

            lblDaoDien.Text = "Director:";
            lblDaoDien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDaoDien.ForeColor = Color.FromArgb(212, 212, 216);
            lblDaoDien.Location = new Point(leftFields, 204);
            lblDaoDien.Size = new Size(rightWidth, 18);

            txtDaoDien.Location = new Point(leftFields, 224);
            txtDaoDien.Size = new Size(rightWidth, 26);
            txtDaoDien.Font = new Font("Segoe UI", 9.5F);
            txtDaoDien.BackColor = Color.FromArgb(39, 39, 42);
            txtDaoDien.ForeColor = Color.White;
            txtDaoDien.BorderStyle = BorderStyle.FixedSingle;

            lblNgayKhoiChieu.Text = "Release Date:";
            lblNgayKhoiChieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNgayKhoiChieu.ForeColor = Color.FromArgb(212, 212, 216);
            lblNgayKhoiChieu.Location = new Point(leftFields, 256);
            lblNgayKhoiChieu.Size = new Size(rightWidth, 18);

            dtpNgayKhoiChieu.Location = new Point(leftFields, 276);
            dtpNgayKhoiChieu.Size = new Size(rightWidth, 26);
            dtpNgayKhoiChieu.Font = new Font("Segoe UI", 9.5F);
            dtpNgayKhoiChieu.Format = DateTimePickerFormat.Custom;
            dtpNgayKhoiChieu.CustomFormat = "dd/MM/yyyy";

            lblTrangThai.Text = "Status:";
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThai.ForeColor = Color.FromArgb(212, 212, 216);
            lblTrangThai.Location = new Point(leftFields, 308);
            lblTrangThai.Size = new Size(rightWidth, 18);

            cboTrangThai.Location = new Point(leftFields, 328);
            cboTrangThai.Size = new Size(rightWidth, 26);
            cboTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboTrangThai.BackColor = Color.FromArgb(39, 39, 42);
            cboTrangThai.ForeColor = Color.White;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;

            // Full width Description
            lblMoTa.Text = "Description / Synopsis:";
            lblMoTa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMoTa.ForeColor = Color.FromArgb(212, 212, 216);
            lblMoTa.Location = new Point(25, 366);
            lblMoTa.Size = new Size(395, 18);

            txtMoTa.Location = new Point(25, 386);
            txtMoTa.Size = new Size(395, 72);
            txtMoTa.Multiline = true;
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Font = new Font("Segoe UI", 9F);
            txtMoTa.BackColor = Color.FromArgb(39, 39, 42);
            txtMoTa.ForeColor = Color.White;
            txtMoTa.BorderStyle = BorderStyle.FixedSingle;

            // Action Buttons Panel
            panelButtons.Location = new Point(25, 470);
            panelButtons.Size = new Size(395, 95);
            panelButtons.Controls.AddRange(new Control[] { btnThemMoi, btnLuu, btnXoa, btnDong });

            btnThemMoi.Text = "✨ New Movie";
            btnThemMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThemMoi.BackColor = Color.FromArgb(39, 39, 42);
            btnThemMoi.ForeColor = Color.FromArgb(244, 244, 245);
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 80);
            btnThemMoi.Location = new Point(0, 5);
            btnThemMoi.Size = new Size(190, 38);
            btnThemMoi.Cursor = Cursors.Hand;
            btnThemMoi.Click += btnThemMoi_Click;

            btnLuu.Text = "💾 Save Movie";
            btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLuu.BackColor = Color.FromArgb(225, 29, 72);
            btnLuu.ForeColor = Color.White;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Location = new Point(200, 5);
            btnLuu.Size = new Size(195, 38);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.Click += btnLuu_Click;

            btnXoa.Text = "🗑️ Delete Movie";
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.BackColor = Color.FromArgb(127, 29, 29);
            btnXoa.ForeColor = Color.FromArgb(254, 202, 202);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.Location = new Point(0, 50);
            btnXoa.Size = new Size(190, 35);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Click += btnXoa_Click;

            btnDong.Text = "Close";
            btnDong.Font = new Font("Segoe UI", 9F);
            btnDong.BackColor = Color.FromArgb(39, 39, 42);
            btnDong.ForeColor = Color.FromArgb(200, 200, 200);
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Location = new Point(200, 50);
            btnDong.Size = new Size(195, 35);
            btnDong.Cursor = Cursors.Hand;
            btnDong.Click += (s, e) => Close();

            panelRight.Controls.AddRange(new Control[] {
                lblGroupChiTiet, picPoster, btnChonAnh, btnXoaAnh,
                lblTenPhim, txtTenPhim,
                lblTheLoai, cboTheLoai,
                lblThoiLuong, nudThoiLuong,
                lblDaoDien, txtDaoDien,
                lblNgayKhoiChieu, dtpNgayKhoiChieu,
                lblTrangThai, cboTrangThai,
                lblMoTa, txtMoTa,
                panelButtons
            });

            // Form Properties
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 665);
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Movie Management - Cinema Management System";
            MinimumSize = new Size(960, 620);

            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Controls.Add(panelHeader);
            Controls.Add(panelTopBar);

            panelHeader.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).EndInit();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudThoiLuong).EndInit();
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopBar;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubTitle;

        private Panel panelLeft;
        private Panel panelSearch;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocTheLoai;
        private ComboBox cboLocTheLoai;
        private DataGridView dgvPhim;
        private Label lblTongSoPhim;

        private Panel panelRight;
        private Label lblGroupChiTiet;
        private PictureBox picPoster;
        private Button btnChonAnh;
        private Button btnXoaAnh;

        private Label lblTenPhim;
        private TextBox txtTenPhim;
        private Label lblTheLoai;
        private ComboBox cboTheLoai;
        private Label lblThoiLuong;
        private NumericUpDown nudThoiLuong;
        private Label lblDaoDien;
        private TextBox txtDaoDien;
        private Label lblNgayKhoiChieu;
        private DateTimePicker dtpNgayKhoiChieu;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblMoTa;
        private TextBox txtMoTa;

        private Panel panelButtons;
        private Button btnThemMoi;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnDong;
    }
}
