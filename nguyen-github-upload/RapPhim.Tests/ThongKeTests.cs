using System.Text.Json;
using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Tests;

public sealed class ThongKeTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "RapPhim-Stats-" + Guid.NewGuid().ToString("N"));
    private readonly string _file;

    public ThongKeTests()
    {
        Directory.CreateDirectory(_directory);
        _file = Path.Combine(_directory, "banve.json");
    }

    [Fact]
    public void JsonStatistics_SumsInvoiceRevenueOnce_AndCountsOnlySoldTickets()
    {
        var first = new TicketSaleInvoice
        {
            Invoice = new HoaDon { MaHoaDon = 1, NgayLap = new DateTime(2026, 12, 1, 10, 0, 0), TongTien = 200000 },
            Tickets = new()
            {
                new Ve { MaVe = 1, MaHoaDon = 1, GiaVe = 100000, TrangThai = "Đã bán" },
                new Ve { MaVe = 2, MaHoaDon = 1, GiaVe = 100000, TrangThai = "Đã bán" },
                new Ve { MaVe = 3, MaHoaDon = 1, GiaVe = 50000, TrangThai = "Đã hủy" }
            }
        };
        var second = new TicketSaleInvoice
        {
            Invoice = new HoaDon { MaHoaDon = 2, NgayLap = new DateTime(2026, 12, 2, 11, 0, 0), TongTien = 75000 },
            Tickets = new() { new Ve { MaVe = 4, MaHoaDon = 2, GiaVe = 75000, TrangThai = "Đã bán" } }
        };
        File.WriteAllText(_file, JsonSerializer.Serialize(new[] { first, second }));

        var report = new JsonThongKeRepository(_file, new Dictionary<int, (int MaPhim, string TenPhim)>()).LayBaoCao(new DateTime(2026, 12, 1), new DateTime(2026, 12, 2));

        Assert.Equal(3, report.TongQuan.SoVe);
        Assert.Equal(2, report.TongQuan.SoHoaDon);
        Assert.Equal(275000m, report.TongQuan.DoanhThu);
        Assert.Equal(2, report.TheoNgay.Count);
        Assert.Equal(200000m, report.TheoNgay[0].DoanhThu);
        Assert.Equal(2, report.TheoNgay[0].SoVe);
    }

    [Fact]
    public void JsonStatistics_ExcludesInvoicesOutsideSelectedDateRange()
    {
        var sale = new TicketSaleInvoice
        {
            Invoice = new HoaDon { MaHoaDon = 1, NgayLap = new DateTime(2026, 11, 30), TongTien = 100000 },
            Tickets = new() { new Ve { MaVe = 1, GiaVe = 100000, TrangThai = "Đã bán" } }
        };
        File.WriteAllText(_file, JsonSerializer.Serialize(new[] { sale }));

        var report = new JsonThongKeRepository(_file, new Dictionary<int, (int MaPhim, string TenPhim)>()).LayBaoCao(new DateTime(2026, 12, 1), new DateTime(2026, 12, 2));

        Assert.Equal(0, report.TongQuan.SoVe);
        Assert.Equal(0, report.TongQuan.SoHoaDon);
        Assert.Equal(0m, report.TongQuan.DoanhThu);
    }

    [Fact]
    public void JsonStatistics_RejectsReversedDateRange()
    {
        var repository = new JsonThongKeRepository(_file, new Dictionary<int, (int MaPhim, string TenPhim)>());
        Assert.Throws<ArgumentException>(() => repository.LayBaoCao(new DateTime(2026, 12, 2), new DateTime(2026, 12, 1)));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }
}
