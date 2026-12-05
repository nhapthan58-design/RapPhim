using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Business logic for Movie Management (CRUD, poster file handling, integrity checks).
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
                return KetQua.ThatBai("Movie title cannot be empty.");

            if (thoiLuong <= 0)
                return KetQua.ThatBai("Movie duration must be greater than 0 minutes.");

            if (string.IsNullOrWhiteSpace(theLoai))
                theLoai = "Action";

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
                TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Now Showing" : trangThai
            };

            if (DataManager.PhimRepo is SqlPhimRepository sqlRepo)
            {
                sqlRepo.Insert(phimMoi);
                DataManager.DanhSachPhim.Add(phimMoi);
            }
            else
            {
                DataManager.DanhSachPhim.Add(phimMoi);
                DataManager.LuuPhim();
            }

            return KetQua.ThanhCongKq($"Added movie '{phimMoi.TenPhim}' successfully (ID: {phimMoi.MaPhim}).");
        }

        public static KetQua CapNhat(int maPhim, string tenPhim, int thoiLuong, string theLoai, string daoDien, DateTime? ngayKhoiChieu, string posterPath, string moTa, string trangThai)
        {
            var phim = DataManager.DanhSachPhim.FirstOrDefault(p => p.MaPhim == maPhim);
            if (phim == null)
                return KetQua.ThatBai($"Movie with ID {maPhim} was not found.");

            if (string.IsNullOrWhiteSpace(tenPhim))
                return KetQua.ThatBai("Movie title cannot be empty.");

            if (thoiLuong <= 0)
                return KetQua.ThatBai("Movie duration must be greater than 0 minutes.");

            phim.TenPhim = tenPhim.Trim();
            phim.ThoiLuong = thoiLuong;
            phim.TheLoai = theLoai?.Trim() ?? "Action";
            phim.DaoDien = daoDien?.Trim() ?? string.Empty;
            phim.NgayKhoiChieu = ngayKhoiChieu;
            phim.PosterPath = posterPath ?? string.Empty;
            phim.MoTa = moTa?.Trim() ?? string.Empty;
            phim.TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Now Showing" : trangThai;

            // Sync movie title and duration to existing showtimes
            foreach (var lc in DataManager.DanhSachLichChieu.Where(l => l.MaPhim == maPhim))
            {
                lc.TenPhim = phim.TenPhim;
                lc.ThoiLuongPhim = phim.ThoiLuong;
            }

            if (DataManager.PhimRepo is SqlPhimRepository sqlRepo)
            {
                sqlRepo.Update(phim);
            }
            else
            {
                DataManager.LuuPhim();
            }
            DataManager.Luu();

            return KetQua.ThanhCongKq($"Updated movie '{phim.TenPhim}' successfully.");
        }

        public static KetQua Xoa(int maPhim)
        {
            var phim = DataManager.DanhSachPhim.FirstOrDefault(p => p.MaPhim == maPhim);
            if (phim == null)
                return KetQua.ThatBai($"Movie with ID {maPhim} was not found.");

            // Integrity check: prevent deleting movies referenced by scheduled showtimes
            int soSuatChieu = DataManager.DanhSachLichChieu.Count(l => l.MaPhim == maPhim);
            if (soSuatChieu > 0)
            {
                return KetQua.ThatBai($"Cannot delete movie '{phim.TenPhim}' because {soSuatChieu} showtime(s) reference it. Please delete or reassign those showtimes first.");
            }

            if (DataManager.PhimRepo is SqlPhimRepository sqlRepo)
            {
                sqlRepo.Delete(maPhim);
                DataManager.DanhSachPhim.Remove(phim);
            }
            else
            {
                DataManager.DanhSachPhim.Remove(phim);
                DataManager.LuuPhim();
            }

            return KetQua.ThanhCongKq($"Deleted movie '{phim.TenPhim}'.");
        }

        /// <summary>
        /// Copies the selected poster image into the application's poster storage directory
        /// with a unique timestamped filename to avoid collisions.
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
        /// Reads an image without holding a file lock on disk (avoids WinForms Image.FromFile lock issues).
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

        /// <summary>
        /// Resolves a movie poster file path from an absolute path, the user's AppData Posters folder,
        /// or the bundled Posters directory next to the executable.
        /// </summary>
        public static string? TimDuongDanPoster(string? posterPath)
        {
            if (string.IsNullOrWhiteSpace(posterPath))
                return null;

            if (File.Exists(posterPath))
                return posterPath;

            string fileName = Path.GetFileName(posterPath);
            string appDataPath = Path.Combine(ThuMucPoster, fileName);
            if (File.Exists(appDataPath))
                return appDataPath;

            string bundledPath = Path.Combine(AppContext.BaseDirectory, "Posters", fileName);
            return File.Exists(bundledPath) ? bundledPath : null;
        }
    }
}
