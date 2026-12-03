namespace RapPhim
{
    partial class FormDangNhap
    {
        private System.ComponentModel.IContainer? components = null;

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
            lblTieuDe = new Label();
            lblTenDangNhap = new Label();
            lblMatKhau = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            lblCheDo = new Label();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.AutoSize = false;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(180, 30, 30);
            lblTieuDe.Location = new Point(0, 20);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(400, 40);
            lblTieuDe.Text = "SYSTEM LOGIN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(30, 85);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Username:";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(140, 82);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(220, 23);
            txtTenDangNhap.TabIndex = 0;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(30, 125);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Password:";
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(140, 122);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(220, 23);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // btnDangNhap
            //
            btnDangNhap.Location = new Point(140, 170);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(100, 32);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Login";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            //
            // btnThoat
            //
            btnThoat.Location = new Point(260, 170);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 32);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Exit";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            //
            // lblCheDo
            //
            lblCheDo.AutoSize = false;
            lblCheDo.ForeColor = Color.DarkOrange;
            lblCheDo.Location = new Point(0, 215);
            lblCheDo.Name = "lblCheDo";
            lblCheDo.Size = new Size(400, 20);
            lblCheDo.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FormDangNhap
            //
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 250);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(btnDangNhap);
            Controls.Add(btnThoat);
            Controls.Add(lblCheDo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cinema - Login";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
        private Label lblCheDo;
    }
}
