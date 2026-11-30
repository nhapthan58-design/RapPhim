namespace RapPhim.Models
{
    public sealed class BanVeHoaDon
    {
        public HoaDon HoaDon { get; set; } = new();
        public List<Ve> Ve { get; set; } = new();
    }
}
