using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// Thrown by a repository when the database detects (inside its own transaction) that a showtime
    /// overlaps another one in the same room. This protects against two machines saving at the same time.
    /// </summary>
    public class XungDotLichException : Exception
    {
        public LichChieu LichXungDot { get; }

        public XungDotLichException(LichChieu lichXungDot)
            : base($"Time conflict with {lichXungDot.TenPhim} ({lichXungDot.GioBatDau:HH:mm} - {lichXungDot.GioKetThuc:HH:mm})")
        {
            LichXungDot = lichXungDot;
        }
    }
}
