using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ Quản lý Phim.
    /// </summary>
    public static class PhimService
    {
        public static string ThuMucPoster
        {
            get
            {
                string baseDir = Environment.GetEnvironmentVariable("RAPPHIM_DATA_DIR")
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RapPhim");
                string posterDir = Path.Combine(baseDir, "Posters");
                if (!Directory.Exists(posterDir))
                {
                    Directory.CreateDirectory(posterDir);
                }
                return posterDir;
            }
        }

        public static KetQua Them(string tenPhim, int thoiLuong, string theLoai, string daoDien, DateTime? ngayKhoiChieu, string posterPath, string moTa, string trangThai)
        {
            if (string.IsNullOrWhiteSpace(tenPhim))
                return KetQua.ThatBai("Tên phim không được để trống.");

            if (thoiLuong <= 0)
                return KetQua.ThatBai("Thời lượng phim phải lớn hơn 0 phút.");

            if (string.IsNullOrWhiteSpace(theLoai))
                theLoai = "Hành động";

            int maxId = DataManager.DanhSachPhim.Count == 0 ? 1 : DataManager.DanhSachPhim.Max(p => p.MaPhim) + 1;

            var phimMoi = new Phim
            {
                MaPhim = maxId,
                TenPhim = tenPhim.Trim(),
                ThoiLuong = thoiLuong,
                TheLoai = theLoai.Trim(),
                DaoDien = daoDien?.Trim() ?? string.Empty,
                NgayKhoiChieu = ngayKhoiChieu,
                PosterPath = posterPath ?? string.Empty,
                MoTa = moTa?.Trim() ?? string.Empty,
                TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Đang chiếu" : trangThai
            };

            DataManager.DanhSachPhim.Add(phimMoi);
            DataManager.LuuPhim();

            return KetQua.ThanhCongKq($"Thêm phim '{phimMoi.TenPhim}' thành công (Mã: {phimMoi.MaPhim}).");
        }

        public static KetQua CapNhat(int maPhim, string tenPhim, int thoiLuong, string theLoai, string daoDien, DateTime? ngayKhoiChieu, string posterPath, string moTa, string trangThai)
        {
            var phim = DataManager.DanhSachPhim.FirstOrDefault(p => p.MaPhim == maPhim);
            if (phim == null)
                return KetQua.ThatBai($"Không tìm thấy phim có mã {maPhim}.");

            if (string.IsNullOrWhiteSpace(tenPhim))
                return KetQua.ThatBai("Tên phim không được để trống.");

            if (thoiLuong <= 0)
                return KetQua.ThatBai("Thời lượng phim phải lớn hơn 0 phút.");

            phim.TenPhim = tenPhim.Trim();
            phim.ThoiLuong = thoiLuong;
            phim.TheLoai = theLoai?.Trim() ?? "Hành động";
            phim.DaoDien = daoDien?.Trim() ?? string.Empty;
            phim.NgayKhoiChieu = ngayKhoiChieu;
            phim.PosterPath = posterPath ?? string.Empty;
            phim.MoTa = moTa?.Trim() ?? string.Empty;
            phim.TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Đang chiếu" : trangThai;

            // Đồng bộ tên phim sang lịch chiếu
            foreach (var lc in DataManager.DanhSachLichChieu.Where(l => l.MaPhim == maPhim))
            {
                lc.TenPhim = phim.TenPhim;
                lc.ThoiLuongPhim = phim.ThoiLuong;
            }

            DataManager.LuuPhim();
            DataManager.Luu();

            return KetQua.ThanhCongKq($"Cập nhật phim '{phim.TenPhim}' thành công.");
        }

        public static KetQua Xoa(int maPhim)
        {
            var phim = DataManager.DanhSachPhim.FirstOrDefault(p => p.MaPhim == maPhim);
            if (phim == null)
                return KetQua.ThatBai($"Không tìm thấy phim có mã {maPhim}.");

            // RÀNG BUỘC TOÀN VẸN: Kiểm tra nếu phim đã có trong lịch chiếu
            int soSuatChieu = DataManager.DanhSachLichChieu.Count(l => l.MaPhim == maPhim);
            if (soSuatChieu > 0)
            {
                return KetQua.ThatBai($"Không thể xóa phim '{phim.TenPhim}' vì đang có {soSuatChieu} suất chiếu trong hệ thống. Hãy xóa hoặc đổi suất chiếu trước!");
            }

            DataManager.DanhSachPhim.Remove(phim);
            DataManager.LuuPhim();

            return KetQua.ThanhCongKq($"Đã xóa phim '{phim.TenPhim}'.");
        }

        /// <summary>
        /// Sao chép ảnh poster người dùng chọn vào thư mục lưu trữ của ứng dụng, tránh trùng tên và quản lý an toàn.
        /// </summary>
        public static string LuuFilePoster(string nguonAnh, int maPhim)
        {
            if (string.IsNullOrWhiteSpace(nguonAnh) || !File.Exists(nguonAnh))
                return string.Empty;

            string ext = Path.GetExtension(nguonAnh);
            string tenFile = $"poster_{maPhim}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}";
            string dichDen = Path.Combine(ThuMucPoster, tenFile);

            File.Copy(nguonAnh, dichDen, overwrite: true);
            return dichDen;
        }

        /// <summary>
        /// Đọc ảnh an toàn không giữ File Lock (tránh lỗi WinForms Image.FromFile khóa file vĩnh viễn trên đĩa).
        /// </summary>
        public static Image? DocAnhKhongKhoaFile(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan))
                return null;

            try
            {
                byte[] bytes = File.ReadAllBytes(duongDan);
                using var ms = new MemoryStream(bytes);
                return Image.FromStream(ms);
            }
            catch
            {
                return null;
            }
        }
    }
}
