using RapPhim.Services;
using RapPhim.Data;
using RapPhim.UI;

namespace RapPhim;

/// <summary>Main navigation dashboard. Managers see administration modules; staff only see ticket sales.</summary>
public partial class Form1 : Form
{
    private static readonly Color Background = Color.FromArgb(18, 18, 20);
    private static readonly Color Surface = Color.FromArgb(28, 28, 32);
    private static readonly Color SurfaceHover = Color.FromArgb(43, 43, 49);
    private static readonly Color Accent = Color.FromArgb(225, 29, 72);
    private readonly FlowLayoutPanel _navigation = new();
    private readonly Label _userLabel = new();
    private readonly Label _welcome = new();
    private readonly Label _status = new();

    public Form1()
    {
        InitializeComponent();
        DataManager.TaiLai();
        BuildDashboard();
        ApplyPermissions();
        ExitConfirmation.Attach(this);
    }

    private void BuildDashboard()
    {
        BackColor = Background;
        ForeColor = Color.FromArgb(244, 244, 245);
        Font = new Font("Segoe UI", 9.5f);
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1120, 720);

        var topAccent = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Accent };
        var header = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Color.FromArgb(24, 24, 28), Padding = new Padding(34, 18, 34, 14) };
        var brand = new Label { Text = "CINEMA  /  MANAGEMENT", AutoSize = true, Font = new Font("Segoe UI", 19, FontStyle.Bold), ForeColor = Color.White, Location = new Point(30, 15) };
        var subtitle = new Label { Text = "OPERATIONS DASHBOARD", AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(161, 161, 170), Location = new Point(33, 57) };
        _userLabel.AutoSize = true; _userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _userLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold); _userLabel.ForeColor = Color.White;
        _userLabel.Location = new Point(Math.Max(700, ClientSize.Width - 340), 35);
        header.Controls.AddRange(new Control[] { brand, subtitle, _userLabel });
        header.Resize += (_, _) => _userLabel.Left = header.ClientSize.Width - _userLabel.Width - 34;

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(42, 26, 42, 20), BackColor = Background };
        var welcomePanel = new Panel { Dock = DockStyle.Top, Height = 96, BackColor = Background };
        _welcome.Text = "Good to see you."; _welcome.AutoSize = true;
        _welcome.Font = new Font("Segoe UI", 25, FontStyle.Bold); _welcome.ForeColor = Color.White; _welcome.Location = new Point(0, 0);
        var intro = new Label { Text = "Choose a workspace to continue managing your cinema.", AutoSize = true,
            ForeColor = Color.FromArgb(161, 161, 170), Font = new Font("Segoe UI", 10.5f), Location = new Point(3, 55) };
        welcomePanel.Controls.AddRange(new Control[] { _welcome, intro });
        _navigation.Dock = DockStyle.Fill;
        _navigation.WrapContents = true; _navigation.AutoScroll = true; _navigation.FlowDirection = FlowDirection.LeftToRight;
        _navigation.Padding = new Padding(0, 8, 0, 8); _navigation.BackColor = Background;
        _status.Dock = DockStyle.Bottom; _status.Height = 32; _status.ForeColor = Color.FromArgb(113, 113, 122);
        _status.TextAlign = ContentAlignment.MiddleLeft;
        content.Controls.Add(_navigation); content.Controls.Add(_status); content.Controls.Add(welcomePanel);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 68, BackColor = Color.FromArgb(24, 24, 28), Padding = new Padding(34, 12, 34, 12) };
        var logout = MakeButton("Sign out", "↪", false); logout.Width = 150; logout.Dock = DockStyle.Right;
        logout.Click += (_, _) => SignOut();
        var version = new Label { Text = "RAPPHIM  •  CINEMA MANAGEMENT SYSTEM  •  v1.0", AutoSize = true,
            ForeColor = Color.FromArgb(113, 113, 122), Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleLeft };
        footer.Controls.Add(logout); footer.Controls.Add(version);
        Controls.Add(content); Controls.Add(footer); Controls.Add(header); Controls.Add(topAccent);

        AddModule("Ticket Sales", "Sell tickets and manage seat selection", "▣", Accent, () => Open(() => new FormBanVe(CurrentEmployeeId())));
        AddModule("Movie Management", "Movies, genres and poster library", "▤", Surface, () => Open(() => new FormQuanLyPhim()), managerOnly: true);
        AddModule("Room Management", "Screening rooms and seat layouts", "▦", Surface, () => Open(() => new FormQuanLyPhongChieu()), managerOnly: true);
        AddModule("Schedule Showtime", "Create and validate screening schedules", "◷", Surface, () => Open(() => new FormXepLich()), managerOnly: true);
        AddModule("Showtime List", "Review, edit and remove showtimes", "☷", Surface, () => Open(() => new FormDanhSachLich()), managerOnly: true);
        AddModule("Employee Management", "Accounts, roles and access status", "♙", Surface, () => Open(() => new FormQuanLyNhanVien()), managerOnly: true);
        AddModule("Revenue Statistics", "Revenue, ticket sales and movie performance", "▥", Surface, () => Open(() => new FormThongKe()), managerOnly: true);
        _status.Text = "●  " + (CauHinhLuuTru.DangDungSql ? "SQL Server connected by configuration" : "Demo mode · local JSON storage");
    }

    private void AddModule(string title, string description, string symbol, Color color, Action action, bool managerOnly = false)
    {
        var card = new Panel { Width = 300, Height = 158, BackColor = Surface, Margin = new Padding(0, 0, 18, 18), Padding = new Padding(18), Cursor = Cursors.Hand, Tag = managerOnly };
        var icon = new Label { Text = symbol, Font = new Font("Segoe UI Symbol", 23, FontStyle.Bold), ForeColor = color == Surface ? Accent : Color.White,
            BackColor = color, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(48, 48), Location = new Point(18, 18) };
        var name = new Label { Text = title, Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 79) };
        var detail = new Label { Text = description, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(161, 161, 170), AutoSize = false, Size = new Size(258, 35), Location = new Point(18, 108) };
        card.Controls.AddRange(new Control[] { icon, name, detail });
        void Run(object? _, EventArgs __)
        {
            if (managerOnly && !PhienDangNhap.YeuCauQuanLy(this)) return;
            action();
        }
        card.Click += Run; foreach (Control child in card.Controls) child.Click += Run;
        card.MouseEnter += (_, _) => card.BackColor = SurfaceHover; card.MouseLeave += (_, _) => card.BackColor = Surface;
        _navigation.Controls.Add(card);
    }

    private void ApplyPermissions()
    {
        bool manager = PhienDangNhap.LaQuanLy;
        string name = string.IsNullOrWhiteSpace(PhienDangNhap.HoTen) ? "Team member" : PhienDangNhap.HoTen;
        _userLabel.Text = $"{name}   ·   {(manager ? "MANAGER" : "STAFF")}";
        _welcome.Text = $"Welcome back, {name.Split(' ')[0]}.";
        foreach (Control control in _navigation.Controls)
            if (control is Panel card && card.Tag is bool managerOnly && managerOnly) card.Visible = manager;
    }

    private static int CurrentEmployeeId() => PhienDangNhap.MaNhanVien > 0 ? PhienDangNhap.MaNhanVien : 1;

    private void Open(Func<Form> create)
    {
        using Form form = create();
        form.ShowDialog(this);
    }

    private void SignOut()
    {
        if (MessageBox.Show(this, "Are you sure you want to sign out?", "Confirm sign out",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        Hide();
        PhienDangNhap.DangXuat();
        using var login = new FormDangNhap();
        if (login.ShowDialog() == DialogResult.OK)
        {
            ApplyPermissions();
            Show();
        }
        else ExitConfirmation.CloseWithoutConfirm(this);
    }

    private static Button MakeButton(string text, string symbol, bool primary)
    {
        var button = new Button { Text = $"{symbol}  {text}", Height = 42, Width = 260,
            BackColor = primary ? Accent : Color.FromArgb(39, 39, 42), ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(63, 63, 70);
        return button;
    }
}
