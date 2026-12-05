using RapPhim.Models;
using RapPhim.Services;
using RapPhim.UI;

namespace RapPhim;

/// <summary>Manager-only revenue dashboard with daily and movie breakdowns.</summary>
public sealed class FormThongKe : Form
{
    private static readonly Color Bg = Color.FromArgb(18, 18, 20);
    private static readonly Color Card = Color.FromArgb(28, 28, 32);
    private static readonly Color Muted = Color.FromArgb(161, 161, 170);
    private static readonly Color Accent = Color.FromArgb(225, 29, 72);
    private readonly DateTimePicker _from = new();
    private readonly DateTimePicker _to = new();
    private readonly Button _refresh = new();
    private readonly DataGridView _grid = new();
    private readonly ChartControl _dailyChart = new();
    private readonly ChartControl _movieChart = new();
    private readonly Label _revenueValue = new();
    private readonly Label _ticketsValue = new();
    private readonly Label _invoicesValue = new();
    private readonly Label _topMovieValue = new();
    private readonly Label _periodLabel = new();
    private BaoCaoThongKe? _current;

    public FormThongKe()
    {
        if (!PhienDangNhap.LaQuanLy)
        {
            Shown += (_, _) => { MessageBox.Show(this, "This function is for Managers only.", "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning); ExitConfirmation.CloseWithoutConfirm(this); };
        }
        BuildUi();
        ExitConfirmation.Attach(this);
        Shown += (_, _) => LoadReport();
    }

    private void BuildUi()
    {
        Text = "Revenue Statistics"; StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized; MinimumSize = new Size(1120, 760);
        BackColor = Bg; ForeColor = Color.White; Font = new Font("Segoe UI", 9.5f);

        var accent = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = Accent };
        var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(24, 24, 28), Padding = new Padding(28, 16, 28, 12) };
        var title = new Label { Text = "Revenue Analytics", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(28, 12) };
        var subtitle = new Label { Text = "Track ticket sales and movie performance", Font = new Font("Segoe UI", 9), ForeColor = Muted, AutoSize = true, Location = new Point(31, 54) };
        header.Controls.AddRange(new Control[] { title, subtitle });

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(26, 20, 26, 20), AutoScroll = true, BackColor = Bg };
        var filter = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Card, Padding = new Padding(16) };
        ConfigureDate(_from); ConfigureDate(_to);
        _from.Value = DateTime.Today.AddDays(-6); _to.Value = DateTime.Today;
        var fromLabel = MakeLabel("FROM DATE", 10, 4, Muted, 8, true);
        var toLabel = MakeLabel("TO DATE", 260, 4, Muted, 8, true);
        _from.SetBounds(10, 27, 220, 32); _to.SetBounds(260, 27, 220, 32);
        _refresh.Text = "↻  Apply filters"; _refresh.SetBounds(510, 25, 160, 36);
        _refresh.BackColor = Accent; _refresh.ForeColor = Color.White; _refresh.FlatStyle = FlatStyle.Flat;
        _refresh.FlatAppearance.BorderSize = 0; _refresh.Font = new Font("Segoe UI", 9, FontStyle.Bold); _refresh.Click += (_, _) => LoadReport();
        filter.Controls.AddRange(new Control[] { fromLabel, toLabel, _from, _to, _refresh });

        var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = 116, ColumnCount = 4, RowCount = 1, BackColor = Bg, Padding = new Padding(0, 14, 0, 12) };
        for (int i = 0; i < 4; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        AddKpi(kpis, 0, "TOTAL REVENUE", _revenueValue, "VND", Accent);
        AddKpi(kpis, 1, "TICKETS SOLD", _ticketsValue, "Paid tickets", Color.FromArgb(59, 130, 246));
        AddKpi(kpis, 2, "INVOICES", _invoicesValue, "Successful invoices", Color.FromArgb(34, 197, 94));
        AddKpi(kpis, 3, "TOP MOVIE", _topMovieValue, "By ticket revenue", Color.FromArgb(168, 85, 247));

        var charts = new TableLayoutPanel { Dock = DockStyle.Top, Height = 330, ColumnCount = 2, RowCount = 1, BackColor = Bg, Padding = new Padding(0, 0, 0, 14) };
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58)); charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        StyleChart(_dailyChart); StyleChart(_movieChart);
        charts.Controls.Add(WrapChart("DAILY REVENUE", _dailyChart), 0, 0);
        charts.Controls.Add(WrapChart("REVENUE BY MOVIE", _movieChart), 1, 0);

        var tablePanel = new Panel { Dock = DockStyle.Top, Height = 310, BackColor = Card, Padding = new Padding(14) };
        var tableTitle = MakeLabel("SALES BREAKDOWN", 14, 10, Color.White, 10, true);
        _periodLabel.Text = "Select a date range to view results"; _periodLabel.AutoSize = true; _periodLabel.ForeColor = Muted; _periodLabel.Location = new Point(16, 38);
        _grid.Dock = DockStyle.Bottom; _grid.Height = 238; _grid.BackgroundColor = Card; _grid.BorderStyle = BorderStyle.None;
        _grid.EnableHeadersVisualStyles = false; _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 39, 42);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        _grid.DefaultCellStyle.BackColor = Card; _grid.DefaultCellStyle.ForeColor = Color.FromArgb(228, 228, 231);
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 30, 45); _grid.DefaultCellStyle.SelectionForeColor = Color.White;
        _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(33, 33, 38);
        _grid.RowHeadersVisible = false; _grid.ReadOnly = true; _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false; _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tablePanel.Controls.AddRange(new Control[] { tableTitle, _periodLabel, _grid });

        body.Controls.Add(tablePanel); body.Controls.Add(charts); body.Controls.Add(kpis); body.Controls.Add(filter);
        Controls.Add(body); Controls.Add(header); Controls.Add(accent);
    }

    private static void ConfigureDate(DateTimePicker picker)
    {
        picker.Format = DateTimePickerFormat.Custom; picker.CustomFormat = "dd MMM yyyy";
        picker.CalendarMonthBackground = Card; picker.Font = new Font("Segoe UI", 9.5f);
    }

    private static Label MakeLabel(string text, int x, int y, Color color, float size, bool bold) =>
        new() { Text = text, AutoSize = true, Location = new Point(x, y), ForeColor = color, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular) };

    private static void AddKpi(TableLayoutPanel host, int column, string title, Label value, string hint, Color accent)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Card, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(14) };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent };
        var heading = MakeLabel(title, 16, 13, Muted, 8, true);
        value.Text = "—"; value.AutoSize = false; value.SetBounds(16, 36, 245, 35); value.Font = new Font("Segoe UI", 17, FontStyle.Bold); value.ForeColor = Color.White;
        var note = MakeLabel(hint, 16, 76, Muted, 8, false);
        panel.Controls.AddRange(new Control[] { stripe, heading, value, note }); host.Controls.Add(panel, column, 0);
    }

    private static Panel WrapChart(string heading, Control chart)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Card, Padding = new Padding(12), Margin = new Padding(0, 0, 12, 0) };
        var label = MakeLabel(heading, 12, 8, Muted, 8, true);
        chart.Dock = DockStyle.Fill; chart.Top = 28;
        panel.Controls.Add(chart); panel.Controls.Add(label); return panel;
    }

    private static void StyleChart(ChartControl chart)
    {
        chart.BackColor = Card; chart.ForeColor = Color.White; chart.Font = new Font("Segoe UI", 8.5f);
    }

    private void LoadReport()
    {
        if (_from.Value.Date > _to.Value.Date)
        {
            MessageBox.Show(this, "The start date must be on or before the end date.", "Invalid date range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            UseWaitCursor = true; _refresh.Enabled = false;
            _current = ThongKeService.LayBaoCao(_from.Value.Date, _to.Value.Date);
            Render(_current);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Unable to load revenue statistics.\n\n" + ex.Message, "Statistics error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { UseWaitCursor = false; _refresh.Enabled = true; }
    }

    private void Render(BaoCaoThongKe report)
    {
        _revenueValue.Text = report.TongQuan.DoanhThu.ToString("N0");
        _ticketsValue.Text = report.TongQuan.SoVe.ToString("N0");
        _invoicesValue.Text = report.TongQuan.SoHoaDon.ToString("N0");
        _topMovieValue.Text = report.TongQuan.PhimDauBang;
        _topMovieValue.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _periodLabel.Text = $"{report.TuNgay:dd MMM yyyy}  —  {report.DenNgay:dd MMM yyyy}    |    {report.TongQuan.SoVe:N0} tickets · {report.TongQuan.SoHoaDon:N0} invoices";
        _dailyChart.SetData(report.TheoNgay.Select(x => (x.Ngay.ToString("dd/MM"), x.DoanhThu)), ChartKind.Column, "Revenue (VND)");
        _movieChart.SetData(report.TheoPhim.Take(8).Select(x => (x.TenPhim, x.DoanhThu)), ChartKind.Pie, "Top 8 movies by revenue");

        if (report.TheoPhim.Count > 0)
        {
            _grid.DataSource = report.TheoPhim.Select((x, index) => new
            {
                Rank = index + 1, Movie = x.TenPhim, Tickets = x.SoVe, RevenueVND = x.DoanhThu,
                RevenueShare = report.TongQuan.DoanhThu <= 0 ? 0 : x.DoanhThu / report.TongQuan.DoanhThu
            }).ToList();
        }
        else
        {
            _grid.DataSource = report.TheoNgay.Select(x => new
            { Date = x.Ngay.ToString("dd MMM yyyy"), Tickets = x.SoVe, Invoices = x.SoHoaDon, RevenueVND = x.DoanhThu }).ToList();
        }
        foreach (string name in new[] { "RevenueVND" })
            if (_grid.Columns[name] != null) _grid.Columns[name]!.DefaultCellStyle.Format = "N0";
        if (_grid.Columns["RevenueShare"] != null) _grid.Columns["RevenueShare"]!.DefaultCellStyle.Format = "P1";
        if (_grid.Columns["Tickets"] != null) _grid.Columns["Tickets"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }
}
