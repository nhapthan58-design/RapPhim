using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Service for managing screening room seats and automatically generating
    /// the seat layout matrix when a new screening room is created.
    /// </summary>
    public static class GheService
    {
        /// <summary>
        /// Auto-generates a seat list for a room based on row and column counts.
        /// - Rows are labeled A to Z (A=1, B=2, C=3...).
        /// - Seat tiers (stored with schema constants compatible with ticket sales &amp; checkout):
        ///   + Standard ("Thường"): Front and outer rows (0 VND surcharge).
        ///   + VIP ("VIP"): Center rows with optimal viewing angle (+20,000 VND surcharge).
        ///   + Couple ("Đôi"): Last row in larger rooms (&gt;= 6 rows, +40,000 VND surcharge).
        /// </summary>
        public static List<Ghe> SinhDanhSachGhe(int maPhong, int soHang, int soCot, int batDauTuMaGhe = 1)
        {
            if (soHang <= 0 || soHang > 26)
                throw new ArgumentException("Row count must be between 1 and 26 (A-Z).", nameof(soHang));
            if (soCot <= 0 || soCot > 30)
                throw new ArgumentException("Seats per row must be between 1 and 30.", nameof(soCot));

            var danhSach = new List<Ghe>();
            int currentId = batDauTuMaGhe;

            // Determine VIP row range (e.g., for a 10-row room, rows 4-7 are VIP)
            int vipHangBatDau = Math.Max(2, (int)Math.Ceiling(soHang * 0.35));
            int vipHangKetThuc = Math.Min(soHang - 1, (int)Math.Ceiling(soHang * 0.75));
            if (soHang <= 4)
            {
                vipHangBatDau = Math.Max(1, soHang / 2);
                vipHangKetThuc = soHang;
            }

            for (int h = 1; h <= soHang; h++)
            {
                char tenHang = (char)('A' + h - 1);

                for (int c = 1; c <= soCot; c++)
                {
                    string tenGhe = $"{tenHang}{c}";
                    string loaiGhe;
                    decimal giaPhuThu;

                    if (h == soHang && soHang >= 6)
                    {
                        loaiGhe = "Đôi";
                        giaPhuThu = 40000;
                    }
                    else if (h >= vipHangBatDau && h <= vipHangKetThuc)
                    {
                        loaiGhe = "VIP";
                        giaPhuThu = 20000;
                    }
                    else
                    {
                        loaiGhe = "Thường";
                        giaPhuThu = 0;
                    }

                    danhSach.Add(new Ghe
                    {
                        MaGhe = currentId++,
                        MaPhong = maPhong,
                        TenGhe = tenGhe,
                        HangGhe = tenHang.ToString(),
                        SoCot = c,
                        LoaiGhe = loaiGhe,
                        GiaPhuThu = giaPhuThu,
                        TrangThai = "Trống"
                    });
                }
            }

            return danhSach;
        }

        /// <summary>
        /// Returns all seats belonging to a screening room.
        /// </summary>
        public static List<Ghe> LayDanhSachGheTheoPhong(int maPhong)
        {
            return DataManager.DanhSachGhe.Where(g => g.MaPhong == maPhong).ToList();
        }

        /// <summary>
        /// Generates and persists the seat matrix for a screening room.
        /// </summary>
        public static List<Ghe> TaoVaLuuGheChoPhong(int maPhong, int soHang, int soCot)
        {
            DataManager.DanhSachGhe.RemoveAll(g => g.MaPhong == maPhong);

            int maxId = DataManager.DanhSachGhe.Count == 0 ? 1 : DataManager.DanhSachGhe.Max(g => g.MaGhe) + 1;
            var gheMoi = SinhDanhSachGhe(maPhong, soHang, soCot, maxId);

            if (DataManager.GheRepo is SqlGheRepository sqlRepo)
            {
                sqlRepo.ReplaceSeatsForRoom(maPhong, gheMoi);
            }

            DataManager.DanhSachGhe.AddRange(gheMoi);

            if (DataManager.GheRepo is not SqlGheRepository)
            {
                DataManager.LuuGhe();
            }

            return gheMoi;
        }

        /// <summary>
        /// Updates a seat's physical status (Available / Maintenance) and persists it.
        /// </summary>
        public static KetQua CapNhatTrangThaiGhe(Ghe ghe, string trangThaiMoi)
        {
            if (ghe == null)
                return KetQua.ThatBai("Seat cannot be null.");

            string normalized = trangThaiMoi switch
            {
                "Available" => "Trống",
                "Maintenance" => "Bảo trì",
                "Trống" => "Trống",
                "Bảo trì" => "Bảo trì",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(normalized))
                return KetQua.ThatBai("Invalid seat status. Allowed values: Available, Maintenance.");

            ghe.TrangThai = normalized;

            if (DataManager.GheRepo is SqlGheRepository sqlRepo)
            {
                sqlRepo.SaveAll(new[] { ghe });
            }
            else
            {
                DataManager.LuuGhe();
            }

            string displayStatus = normalized == "Trống" ? "Available" : "Maintenance";
            return KetQua.ThanhCongKq($"Seat {ghe.TenGhe} updated to '{displayStatus}'.");
        }

        /// <summary>Formats stored seat tier names to English UI labels.</summary>
        public static string DinhDangLoaiGhe(string? loaiGhe) => loaiGhe switch
        {
            "VIP" => "VIP",
            "Đôi" => "Couple",
            _ => "Standard"
        };
    }
}
