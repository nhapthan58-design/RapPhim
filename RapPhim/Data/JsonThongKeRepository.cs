using System.Text.Json;
using RapPhim.Models;
using RapPhim.Data;

namespace RapPhim.Data;

/// <summary>Statistics fallback over the same banve.json file used by the ticket-sales JSON repository.</summary>
public sealed class JsonThongKeRepository : IThongKeRepository
{
    private readonly string _path;
    private readonly IReadOnlyDictionary<int, (int MaPhim, string TenPhim)>? _showtimeMovieMap;
    public JsonThongKeRepository(string? path = null,
        IReadOnlyDictionary<int, (int MaPhim, string TenPhim)>? showtimeMovieMap = null)
    {
        string root = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR") ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
        _path = path ?? Path.Combine(root, "banve.json");
        _showtimeMovieMap = showtimeMovieMap;
    }

    public BaoCaoThongKe LayBaoCao(DateTime tuNgay, DateTime denNgay)
    {
        tuNgay = tuNgay.Date; denNgay = denNgay.Date;
        if (tuNgay > denNgay) throw new ArgumentException("Start date must not be after end date.");
        List<TicketSaleInvoice> sales = File.Exists(_path)
            ? JsonSerializer.Deserialize<List<TicketSaleInvoice>>(File.ReadAllText(_path)) ?? new()
            : new();
        var included = sales.Where(s => s.Invoice.NgayLap.Date >= tuNgay && s.Invoice.NgayLap.Date <= denNgay)
            .Select(s => new { s.Invoice, Tickets = s.Tickets.Where(t => string.Equals(t.TrangThai, "Đã bán", StringComparison.OrdinalIgnoreCase)).ToList() })
            .Where(s => s.Tickets.Count > 0).ToList();
        var daily = included.GroupBy(s => s.Invoice.NgayLap.Date).OrderBy(g => g.Key)
            .Select(g => new DoanhThuTheoNgay(g.Key, g.Sum(x => x.Tickets.Count), g.Count(), g.Sum(x => x.Invoice.TongTien))).ToList();
        // Ticket JSON stores showtime IDs. Resolve those IDs through the same showtime/movie
        // catalogs used by the app so demo mode can also provide a movie breakdown.
        var showtimeMap = _showtimeMovieMap ?? DataManager.DanhSachLichChieu.ToDictionary(
            x => x.MaLichChieu, x => (x.MaPhim, x.TenPhim));
        var movieRows = included.SelectMany(s => s.Tickets)
            .Where(t => showtimeMap.ContainsKey(t.MaLichChieu))
            .GroupBy(t => showtimeMap[t.MaLichChieu].MaPhim)
            .Select(g => new DoanhThuTheoPhim(g.Key,
                showtimeMap.Values.First(x => x.MaPhim == g.Key).TenPhim,
                g.Count(), g.Sum(t => t.GiaVe)))
            .OrderByDescending(x => x.DoanhThu).ThenByDescending(x => x.SoVe).ToList();
        var totalTickets = included.Sum(s => s.Tickets.Count);
        var totalRevenue = included.Sum(s => s.Invoice.TongTien);
        string topMovie = movieRows.FirstOrDefault()?.TenPhim ?? "No movie data";
        return new(tuNgay, denNgay, new(totalTickets, included.Count, totalRevenue, topMovie), daily, movieRows);
    }
}
