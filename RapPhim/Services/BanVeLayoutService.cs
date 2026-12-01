using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>Pure rules used by the ticket-sale seat map and covered by unit tests.</summary>
    public static class BanVeLayoutService
    {
        public const int ChieuRongToiThieu = 920;

        public static int TinhChieuRongSoDo(int maxCols, int seatWidth = 48, int seatGap = 8)
        {
            if (maxCols < 0) throw new ArgumentOutOfRangeException(nameof(maxCols));
            if (seatWidth <= 0) throw new ArgumentOutOfRangeException(nameof(seatWidth));
            if (seatGap < 0) throw new ArgumentOutOfRangeException(nameof(seatGap));
            return Math.Max(ChieuRongToiThieu, maxCols * (seatWidth + seatGap) + 80);
        }

        /// <summary>Toggle a seat ID in the selected set. Returns true when selected after the toggle.</summary>
        public static bool DoiTrangThaiChon(HashSet<int> gheDangChon, int maGhe)
        {
            ArgumentNullException.ThrowIfNull(gheDangChon);
            if (!gheDangChon.Add(maGhe)) gheDangChon.Remove(maGhe);
            return gheDangChon.Contains(maGhe);
        }

        public static bool CoTheChonGhe(Ghe ghe, bool daBan)
        {
            ArgumentNullException.ThrowIfNull(ghe);
            return !daBan && string.Equals(ghe.TrangThai, "Trống", StringComparison.OrdinalIgnoreCase);
        }
    }
}
