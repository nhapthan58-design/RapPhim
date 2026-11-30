using System.Text.Json;
using RapPhim.Models;

namespace RapPhim.Data
{
    public sealed class JsonBanVeRepository : IBanVeRepository
    {
        public bool CapNhatSoVeTrongGiaoDich => false;
        private static readonly object Sync = new();
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private readonly string _filePath;

        public JsonBanVeRepository(string? filePath = null)
        {
            string baseDir = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
            _filePath = filePath ?? Path.Combine(baseDir, "banve.json");
        }

        public decimal LayGiaGoc(int maLichChieu) => 75000m;

        public IReadOnlyList<Ve> LayVeDaBan(int maLichChieu)
        {
            lock (Sync)
            {
                return DocTatCa().SelectMany(h => h.Ve)
                    .Where(v => v.MaLichChieu == maLichChieu && v.TrangThai == "\u0110\u00e3 b\u00e1n")
                    .Select(SaoChepVe)
                    .ToList();
            }
        }

        public BanVeHoaDon TaoHoaDon(HoaDon hoaDon, IReadOnlyList<Ve> ve)
        {
            lock (Sync)
            {
                var danhSach = DocTatCa();
                var gheDaBan = danhSach.SelectMany(h => h.Ve)
                    .Where(v => v.MaLichChieu == ve[0].MaLichChieu && v.TrangThai == "\u0110\u00e3 b\u00e1n")
                    .Select(v => v.MaGhe)
                    .ToHashSet();
                if (ve.Any(v => gheDaBan.Contains(v.MaGhe)))
                    throw new InvalidOperationException("\u0110\u00e3 c\u00f3 gh\u1ebf \u0111\u01b0\u1ee3c b\u00e1n.");

                int maHoaDon = danhSach.Select(h => h.HoaDon.MaHoaDon).DefaultIfEmpty(0).Max() + 1;
                int maVe = danhSach.SelectMany(h => h.Ve).Select(v => v.MaVe).DefaultIfEmpty(0).Max();
                hoaDon.MaHoaDon = maHoaDon;
                var chiTiet = ve.Select(item =>
                {
                    var ticket = SaoChepVe(item);
                    ticket.MaVe = ++maVe;
                    ticket.MaHoaDon = maHoaDon;
                    ticket.NgayBan = hoaDon.NgayLap;
                    ticket.TrangThai = "\u0110\u00e3 b\u00e1n";
                    return ticket;
                }).ToList();
                var aggregate = new BanVeHoaDon { HoaDon = hoaDon, Ve = chiTiet };
                danhSach.Add(aggregate);
                GhiTatCa(danhSach);
                return aggregate;
            }
        }

        private List<BanVeHoaDon> DocTatCa()
        {
            if (!File.Exists(_filePath)) return new List<BanVeHoaDon>();
            return JsonSerializer.Deserialize<List<BanVeHoaDon>>(File.ReadAllText(_filePath), Options) ?? new List<BanVeHoaDon>();
        }

        private void GhiTatCa(IEnumerable<BanVeHoaDon> danhSach)
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string tmp = _filePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(danhSach, Options));
            File.Move(tmp, _filePath, overwrite: true);
        }

        private static Ve SaoChepVe(Ve source) => new()
        {
            MaVe = source.MaVe,
            MaHoaDon = source.MaHoaDon,
            MaLichChieu = source.MaLichChieu,
            MaGhe = source.MaGhe,
            GiaVe = source.GiaVe,
            NgayBan = source.NgayBan,
            TrangThai = source.TrangThai
        };
    }
}
