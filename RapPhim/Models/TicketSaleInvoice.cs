using System.Text.Json.Serialization;

namespace RapPhim.Models
{
    public sealed class TicketSaleInvoice
    {
        [JsonPropertyName("HoaDon")]
        public HoaDon Invoice { get; set; } = new();

        [JsonPropertyName("Ve")]
        public List<Ve> Tickets { get; set; } = new();
    }
}
