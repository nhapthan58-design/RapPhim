using Microsoft.Data.SqlClient;
using System.Data;
using RapPhim.Models;

namespace RapPhim.Data;

/// <summary>Reads completed sales from the team's seven-table SQL schema.</summary>
public sealed class SqlThongKeRepository : IThongKeRepository
{
    private readonly string _connectionString;
    public SqlThongKeRepository(string connectionString) =>
        _connectionString = string.IsNullOrWhiteSpace(connectionString)
            ? throw new ArgumentException("A SQL connection string is required.", nameof(connectionString))
            : connectionString;

    public BaoCaoThongKe LayBaoCao(DateTime tuNgay, DateTime denNgay)
    {
        tuNgay = tuNgay.Date;
        denNgay = denNgay.Date;
        if (tuNgay > denNgay) throw new ArgumentException("Start date must not be after end date.");
        DateTime denNgayExclusive = denNgay.AddDays(1);
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        // Invoice total is aggregated once per invoice. Joining raw invoice totals to Ve
        // and summing would multiply an invoice total by its number of tickets.
        const string summarySql = @"
WITH InvoiceSales AS
(
    SELECT hd.MaHoaDon, hd.NgayLap, hd.TongTien,
           COUNT(v.MaVe) AS TicketCount
    FROM dbo.HoaDon hd
    INNER JOIN dbo.Ve v ON v.MaHoaDon = hd.MaHoaDon AND v.TrangThai = N'Đã bán'
    WHERE hd.NgayLap >= @from AND hd.NgayLap < @to
    GROUP BY hd.MaHoaDon, hd.NgayLap, hd.TongTien
)
SELECT COUNT(*) AS InvoiceCount, COALESCE(SUM(TicketCount), 0) AS TicketCount,
       COALESCE(SUM(TongTien), 0) AS Revenue
FROM InvoiceSales;";
        int invoiceCount, ticketCount; decimal revenue;
        using (var command = new SqlCommand(summarySql, connection))
        {
            AddDates(command, tuNgay, denNgayExclusive);
            using var reader = command.ExecuteReader();
            reader.Read();
            invoiceCount = reader.GetInt32(0);
            ticketCount = Convert.ToInt32(reader.GetValue(1));
            revenue = reader.GetDecimal(2);
        }

        const string dailySql = @"
WITH InvoiceSales AS
(
    SELECT hd.MaHoaDon, CAST(hd.NgayLap AS date) AS SaleDate, hd.TongTien,
           COUNT(v.MaVe) AS TicketCount
    FROM dbo.HoaDon hd
    INNER JOIN dbo.Ve v ON v.MaHoaDon = hd.MaHoaDon AND v.TrangThai = N'Đã bán'
    WHERE hd.NgayLap >= @from AND hd.NgayLap < @to
    GROUP BY hd.MaHoaDon, CAST(hd.NgayLap AS date), hd.TongTien
)
SELECT SaleDate, SUM(TicketCount) AS TicketCount, COUNT(*) AS InvoiceCount,
       SUM(TongTien) AS Revenue
FROM InvoiceSales GROUP BY SaleDate ORDER BY SaleDate;";
        var daily = new List<DoanhThuTheoNgay>();
        using (var command = new SqlCommand(dailySql, connection))
        {
            AddDates(command, tuNgay, denNgayExclusive);
            using var reader = command.ExecuteReader();
            while (reader.Read()) daily.Add(new(reader.GetDateTime(0), Convert.ToInt32(reader.GetValue(1)),
                reader.GetInt32(2), reader.GetDecimal(3)));
        }

        // Movie revenue is derived from ticket prices, not repeated invoice totals.
        const string movieSql = @"
SELECT p.MaPhim, p.TenPhim, COUNT(v.MaVe) AS TicketCount,
       COALESCE(SUM(v.GiaVe), 0) AS Revenue
FROM dbo.Ve v
INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = v.MaHoaDon
INNER JOIN dbo.LichChieu lc ON lc.MaLichChieu = v.MaLichChieu
INNER JOIN dbo.Phim p ON p.MaPhim = lc.MaPhim
WHERE hd.NgayLap >= @from AND hd.NgayLap < @to AND v.TrangThai = N'Đã bán'
GROUP BY p.MaPhim, p.TenPhim
ORDER BY Revenue DESC, TicketCount DESC, p.TenPhim;";
        var movies = new List<DoanhThuTheoPhim>();
        using (var command = new SqlCommand(movieSql, connection))
        {
            AddDates(command, tuNgay, denNgayExclusive);
            using var reader = command.ExecuteReader();
            while (reader.Read()) movies.Add(new(reader.GetInt32(0), reader.GetString(1),
                Convert.ToInt32(reader.GetValue(2)), reader.GetDecimal(3)));
        }

        string topMovie = movies.FirstOrDefault()?.TenPhim ?? "—";
        return new(tuNgay, denNgay, new(ticketCount, invoiceCount, revenue, topMovie), daily, movies);
    }

    private static void AddDates(SqlCommand command, DateTime from, DateTime to)
    {
        command.Parameters.Add("@from", SqlDbType.DateTime).Value = from;
        command.Parameters.Add("@to", SqlDbType.DateTime).Value = to;
    }
}
