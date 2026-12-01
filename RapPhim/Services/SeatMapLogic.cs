using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>Pure seat-map layout and selection rules shared by the ticket UI and tests.</summary>
    public static class SeatMapLogic
    {
        public static int TinhChieuRong(int maxCols, int seatWidth = 48, int seatGap = 8)
        {
            if (maxCols < 0) throw new ArgumentOutOfRangeException(nameof(maxCols));
            if (seatWidth <= 0) throw new ArgumentOutOfRangeException(nameof(seatWidth));
            if (seatGap < 0) throw new ArgumentOutOfRangeException(nameof(seatGap));
            return Math.Max(920, maxCols * (seatWidth + seatGap) + 80);
        }

        public static bool CoTheChon(Ghe ghe, IReadOnlySet<int> gheDaBan)
        {
            ArgumentNullException.ThrowIfNull(ghe);
            ArgumentNullException.ThrowIfNull(gheDaBan);
            return ghe.TrangThai == "Trống" && !gheDaBan.Contains(ghe.MaGhe);
        }

        /// <returns>true when the seat is selected after this toggle.</returns>
        public static bool Toggle(HashSet<int> gheDangChon, int maGhe)
        {
            ArgumentNullException.ThrowIfNull(gheDangChon);
            if (gheDangChon.Contains(maGhe))
            {
                gheDangChon.Remove(maGhe);
                return false;
            }

            gheDangChon.Add(maGhe);
            return true;
        }
    }
}
