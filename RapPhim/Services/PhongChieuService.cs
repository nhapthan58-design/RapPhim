using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Business logic for Screening Room Management (CRUD and automatic seat generation).
    /// </summary>
    public static class PhongChieuService
    {
        private static string NormalizeRoomStatus(string? status) => status?.Trim() switch
        {
            "Active" => "Hoạt động",
            "Maintenance" => "Bảo trì",
            "Bảo trì" => "Bảo trì",
            _ => "Hoạt động"
        };

        public static KetQua Them(string tenPhong, string loaiPhong, int soHang, int soCot, string trangThai = "Hoạt động")
        {
            if (string.IsNullOrWhiteSpace(tenPhong))
                return KetQua.ThatBai("Room name cannot be empty.");

            if (soHang <= 0 || soHang > 26)
                return KetQua.ThatBai("Row count must be between 1 and 26 (A-Z).");

            if (soCot <= 0 || soCot > 30)
                return KetQua.ThatBai("Seats per row must be between 1 and 30.");

            int maxId = DataManager.DanhSachPhongChieu.Count == 0 ? 1 : DataManager.DanhSachPhongChieu.Max(p => p.MaPhong) + 1;
            int tongSoGhe = soHang * soCot;

            var phongMoi = new PhongChieu
            {
                MaPhong = maxId,
                TenPhong = tenPhong.Trim(),
                LoaiPhong = string.IsNullOrWhiteSpace(loaiPhong) ? "2D" : loaiPhong.Trim(),
                SoHang = soHang,
                SoCot = soCot,
                SoGhe = tongSoGhe,
                TrangThai = NormalizeRoomStatus(trangThai)
            };

            if (DataManager.PhongChieuRepo is SqlPhongChieuRepository sqlRepo)
            {
                sqlRepo.Insert(phongMoi);
                DataManager.DanhSachPhongChieu.Add(phongMoi);
            }
            else
            {
                DataManager.DanhSachPhongChieu.Add(phongMoi);
                DataManager.LuuPhongChieu();
            }

            // Auto-generate empty seats for the newly created room
            var danhSachGhe = GheService.TaoVaLuuGheChoPhong(phongMoi.MaPhong, soHang, soCot);

            return KetQua.ThanhCongKq($"Added room '{phongMoi.TenPhong}' with {danhSachGhe.Count} auto-generated seats.");
        }

        public static KetQua CapNhat(int maPhong, string tenPhong, string loaiPhong, int soHang, int soCot, string trangThai, bool taoLaiGhe = false)
        {
            var phong = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == maPhong);
            if (phong == null)
                return KetQua.ThatBai($"Screening room with ID {maPhong} was not found.");

            if (string.IsNullOrWhiteSpace(tenPhong))
                return KetQua.ThatBai("Room name cannot be empty.");

            if (soHang <= 0 || soHang > 26)
                return KetQua.ThatBai("Row count must be between 1 and 26.");

            if (soCot <= 0 || soCot > 30)
                return KetQua.ThatBai("Seats per row must be between 1 and 30.");

            bool kichThuocThayDoi = (phong.SoHang != soHang || phong.SoCot != soCot);

            if (kichThuocThayDoi || taoLaiGhe)
            {
                bool coVeDaBan = DataManager.DanhSachLichChieu.Any(l =>
                    l.MaPhong == maPhong &&
                    (l.SoVeDaBan > 0 || DataManager.VeDaBanProvider.DemVeDaBan(l.MaLichChieu) > 0));
                if (coVeDaBan)
                {
                    return KetQua.ThatBai("Cannot modify seat layout because this room has showtimes with sold tickets.");
                }
            }

            phong.TenPhong = tenPhong.Trim();
            phong.LoaiPhong = string.IsNullOrWhiteSpace(loaiPhong) ? "2D" : loaiPhong.Trim();
            phong.SoHang = soHang;
            phong.SoCot = soCot;
            phong.SoGhe = soHang * soCot;
            phong.TrangThai = NormalizeRoomStatus(trangThai);

            if (DataManager.PhongChieuRepo is SqlPhongChieuRepository sqlRepo)
            {
                sqlRepo.Update(phong);
            }
            else
            {
                DataManager.LuuPhongChieu();
            }

            if (kichThuocThayDoi || taoLaiGhe)
            {
                GheService.TaoVaLuuGheChoPhong(maPhong, soHang, soCot);
            }

            // Sync room name to showtimes
            foreach (var lc in DataManager.DanhSachLichChieu.Where(l => l.MaPhong == maPhong))
            {
                lc.TenPhong = phong.TenPhong;
            }
            DataManager.Luu();

            return KetQua.ThanhCongKq($"Updated room '{phong.TenPhong}' successfully.");
        }

        public static KetQua Xoa(int maPhong)
        {
            var phong = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == maPhong);
            if (phong == null)
                return KetQua.ThatBai($"Screening room with ID {maPhong} was not found.");

            // Integrity check: prevent deleting rooms referenced by scheduled showtimes
            int soSuatChieu = DataManager.DanhSachLichChieu.Count(l => l.MaPhong == maPhong);
            if (soSuatChieu > 0)
            {
                return KetQua.ThatBai($"Cannot delete room '{phong.TenPhong}' because {soSuatChieu} showtime(s) are scheduled in it. Please delete or reassign those showtimes first.");
            }

            if (DataManager.PhongChieuRepo is SqlPhongChieuRepository sqlRepo)
            {
                sqlRepo.Delete(maPhong); // Cascades to Ghe table in SQL Server
                DataManager.DanhSachPhongChieu.Remove(phong);
                DataManager.DanhSachGhe.RemoveAll(g => g.MaPhong == maPhong);
            }
            else
            {
                DataManager.DanhSachPhongChieu.Remove(phong);
                DataManager.LuuPhongChieu();

                DataManager.DanhSachGhe.RemoveAll(g => g.MaPhong == maPhong);
                DataManager.LuuGhe();
            }

            return KetQua.ThanhCongKq($"Deleted room '{phong.TenPhong}' and all of its seats.");
        }
    }
}
