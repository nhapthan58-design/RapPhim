using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Service xử lý danh sách ghế ngồi trong phòng chiếu.
    /// Tự động sinh danh sách ghế trống theo ma trận hàng/cột khi tạo phòng mới.
    /// </summary>
    public static class GheService
    {
        /// <summary>
        /// Tự động sinh danh sách ghế cho phòng chiếu dựa trên số hàng và số cột.
        /// - Hàng ghế được đặt tên từ A đến Z (A=1, B=2, C=3...).
        /// - Phân loại:
        ///   + Ghế Thường (Standard): Hàng đầu và các hàng thông thường (phụ thu 0đ).
        ///   + Ghế VIP: Các hàng ở giữa có góc nhìn đẹp nhất (phụ thu 20.000đ).
        ///   + Ghế Đôi (Sweetbox): Hàng ghế cuối cùng nếu phòng lớn (phụ thu 40.000đ).
        /// </summary>
        public static List<Ghe> SinhDanhSachGhe(int maPhong, int soHang, int soCot, int batDauTuMaGhe = 1)
        {
            if (soHang <= 0 || soHang > 26)
                throw new ArgumentException("Số hàng ghế phải từ 1 đến 26 (tương ứng A-Z).", nameof(soHang));
            if (soCot <= 0 || soCot > 30)
                throw new ArgumentException("Số ghế mỗi hàng phải từ 1 đến 30.", nameof(soCot));

            var danhSach = new List<Ghe>();
            int currentId = batDauTuMaGhe;

            // Xác định dải hàng ghế VIP
            // Ví dụ: phòng 10 hàng -> hàng 4,5,6,7 là VIP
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
                        // Hàng cuối cùng của phòng lớn là ghế Đôi
                        loaiGhe = "Đôi";
                        giaPhuThu = 40000;
                    }
                    else if (h >= vipHangBatDau && h <= vipHangKetThuc)
                    {
                        // Các hàng vàng ở trung tâm là ghế VIP
                        loaiGhe = "VIP";
                        giaPhuThu = 20000;
                    }
                    else
                    {
                        // Còn lại là ghế Thường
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
        /// Lấy danh sách ghế của một phòng chiếu.
        /// </summary>
        public static List<Ghe> LayDanhSachGheTheoPhong(int maPhong)
        {
            return DataManager.DanhSachGhe.Where(g => g.MaPhong == maPhong).ToList();
        }

        /// <summary>
        /// Khởi tạo và lưu danh sách ghế tự động cho phòng chiếu vào DataManager.
        /// </summary>
        public static List<Ghe> TaoVaLuuGheChoPhong(int maPhong, int soHang, int soCot)
        {
            // Xóa các ghế cũ của phòng này nếu có
            DataManager.DanhSachGhe.RemoveAll(g => g.MaPhong == maPhong);

            int maxId = DataManager.DanhSachGhe.Count == 0 ? 1 : DataManager.DanhSachGhe.Max(g => g.MaGhe) + 1;
            var gheMoi = SinhDanhSachGhe(maPhong, soHang, soCot, maxId);

            DataManager.DanhSachGhe.AddRange(gheMoi);
            DataManager.LuuGhe();

            return gheMoi;
        }
    }
}
