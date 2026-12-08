namespace RapPhim
{
    partial class FormQuanLyNhanVien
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


        private void InitializeComponent()
        {
            lblMa = new Label();
            lblTen = new Label();
            lblHoTen = new Label();
            lblMk = new Label();
            lblSdt = new Label();
            lblEmail = new Label();
            lblVaiTro = new Label();
            lblTrangThai = new Label();
            dgvNhanVien = new DataGridView();
            txtMa = new TextBox();
            txtTenDangNhap = new TextBox();
            txtHoTen = new TextBox();
            txtMatKhau = new TextBox();
            txtSoDienThoai = new TextBox();
            txtEmail = new TextBox();
            cboVaiTro = new ComboBox();
            cboTrangThai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnDatLaiMatKhau = new Button();
            btnLamMoi = new Button();
            lblGhiChu = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            //
            // dgvNhanVien
            //
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.Location = new Point(15, 15);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(730, 230);
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            //
            // Labels
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 265);
            lblMa.Name = "lblMa";
            lblMa.Text = "Emp. ID:";
            lblTen.AutoSize = true;
            lblTen.Location = new Point(15, 300);
            lblTen.Name = "lblTen";
            lblTen.Text = "Username:";
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(15, 335);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Full name:";
            lblMk.AutoSize = true;
            lblMk.Location = new Point(15, 370);
            lblMk.Name = "lblMk";
            lblMk.Text = "Password:";
            lblSdt.AutoSize = true;
            lblSdt.Location = new Point(395, 265);
            lblSdt.Name = "lblSdt";
            lblSdt.Text = "Phone:";
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(395, 300);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email:";
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(395, 335);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Role:";
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(395, 370);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Status:";
            //
            // Left column
            //
            txtMa.Location = new Point(120, 262);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(80, 23);

            txtTenDangNhap.Location = new Point(120, 297);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(220, 23);

            txtHoTen.Location = new Point(120, 332);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(220, 23);

            txtMatKhau.Location = new Point(120, 367);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(220, 23);
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // Right column
            //
            txtSoDienThoai.Location = new Point(490, 262);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(250, 23);

            txtEmail.Location = new Point(490, 297);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 23);

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Items.AddRange(new object[] { "Manager", "Employee" });
            cboVaiTro.Location = new Point(490, 332);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(250, 23);

            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Active", "Locked" });
            cboTrangThai.Location = new Point(490, 367);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(250, 23);
            //
            // Buttons
            //
            btnThem.Location = new Point(15, 415);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(120, 35);
            btnThem.Text = "Add";
            btnThem.Click += btnThem_Click;

            btnSua.Location = new Point(145, 415);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(120, 35);
            btnSua.Text = "Edit";
            btnSua.Click += btnSua_Click;

            btnXoa.Location = new Point(275, 415);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(120, 35);
            btnXoa.Text = "Delete";
            btnXoa.Click += btnXoa_Click;

            btnDatLaiMatKhau.Location = new Point(405, 415);
            btnDatLaiMatKhau.Name = "btnDatLaiMatKhau";
            btnDatLaiMatKhau.Size = new Size(190, 35);
            btnDatLaiMatKhau.Text = "Change / reset password";
            btnDatLaiMatKhau.Click += btnDatLaiMatKhau_Click;

            btnLamMoi.Location = new Point(605, 415);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(140, 35);
            btnLamMoi.Text = "Clear";
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // lblGhiChu
            //
            lblGhiChu.AutoSize = false;
            lblGhiChu.ForeColor = Color.DimGray;
            lblGhiChu.Location = new Point(15, 462);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(730, 36);
            lblGhiChu.Text = "Enter a password only when adding a new employee or changing a password (min. 6 characters, hashed with SHA256). " +
                             "Employees who already have invoices cannot be deleted: set Status to Khoa (locked) instead.";
            //
            // FormQuanLyNhanVien
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 505);
            Controls.Add(dgvNhanVien);
            Controls.Add(lblMa);
            Controls.Add(txtMa);
            Controls.Add(lblTen);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblMk);
            Controls.Add(txtMatKhau);
            Controls.Add(lblSdt);
            Controls.Add(txtSoDienThoai);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblVaiTro);
            Controls.Add(cboVaiTro);
            Controls.Add(lblTrangThai);
            Controls.Add(cboTrangThai);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnDatLaiMatKhau);
            Controls.Add(btnLamMoi);
            Controls.Add(lblGhiChu);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormQuanLyNhanVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Employee Management";
            Load += FormQuanLyNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblMa;
        private Label lblTen;
        private Label lblHoTen;
        private Label lblMk;
        private Label lblSdt;
        private Label lblEmail;
        private Label lblVaiTro;
        private Label lblTrangThai;
        private DataGridView dgvNhanVien;
        private TextBox txtMa;
        private TextBox txtTenDangNhap;
        private TextBox txtHoTen;
        private TextBox txtMatKhau;
        private TextBox txtSoDienThoai;
        private TextBox txtEmail;
        private ComboBox cboVaiTro;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnDatLaiMatKhau;
        private Button btnLamMoi;
        private Label lblGhiChu;
    }
}
