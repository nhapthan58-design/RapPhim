using RapPhim.Data;
using RapPhim.Models;

namespace RapPhim.Services
{
    /// <summary>
    /// Service xử lý nghiệp vụ Quản lý Phòng chiếu.
    /// </summary>
    public static class PhongChieuService
    {
        public static KetQua Them(string tenPhong, string loaiPhong, int soHang, int soCot, string trangThai = "Hoạt động")
        {
            if (string.IsNullOrWhiteSpace(tenPhong))
                return KetQua.ThatBai("Tên phòng chiếu không được để trống.");

            if (soHang <= 0 || soHang > 26)
                return KetQua.ThatBai("Số hàng ghế phải từ 1 đến 26 (A-Z).");

            if (soCot <= 0 || soCot > 30)
                return KetQua.ThatBai("Số ghế mỗi hàng phải từ 1 đến 30.");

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
                TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Hoạt động" : trangThai
            };

            DataManager.DanhSachPhongChieu.Add(phongMoi);
            DataManager.LuuPhongChieu();

            // Tự động sinh danh sách ghế trống lưu vào CSDL/DataManager
            var danhSachGhe = GheService.TaoVaLuuGheChoPhong(phongMoi.MaPhong, soHang, soCot);

            return KetQua.ThanhCongKq($"Thêm phòng '{phongMoi.TenPhong}' thành công với {danhSachGhe.Count} ghế trống được tự động sinh.");
        }

        public static KetQua CapNhat(int maPhong, string tenPhong, string loaiPhong, int soHang, int soCot, string trangThai, bool taoLaiGhe = false)
        {
            var phong = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == maPhong);
            if (phong == null)
                return KetQua.ThatBai($"Không tìm thấy phòng chiếu có mã {maPhong}.");

            if (string.IsNullOrWhiteSpace(tenPhong))
                return KetQua.ThatBai("Tên phòng chiếu không được để trống.");

            if (soHang <= 0 || soHang > 26)
                return KetQua.ThatBai("Số hàng ghế phải từ 1 đến 26.");

            if (soCot <= 0 || soCot > 30)
                return KetQua.ThatBai("Số ghế mỗi hàng phải từ 1 đến 30.");

            bool kichThuocThayDoi = (phong.SoHang != soHang || phong.SoCot != soCot);

            phong.TenPhong = tenPhong.Trim();
            phong.LoaiPhong = string.IsNullOrWhiteSpace(loaiPhong) ? "2D" : loaiPhong.Trim();
            phong.SoHang = soHang;
            phong.SoCot = soCot;
            phong.SoGhe = soHang * soCot;
            phong.TrangThai = string.IsNullOrWhiteSpace(trangThai) ? "Hoạt động" : trangThai;

            // Nếu kích thước thay đổi hoặc yêu cầu tạo lại ghế
            if (kichThuocThayDoi || taoLaiGhe)
            {
                // Kiểm tra xem phòng có suất chiếu nào đã bán vé chưa
                bool coVeDaBan = DataManager.DanhSachLichChieu.Any(l => l.MaPhong == maPhong && l.SoVeDaBan > 0);
                if (coVeDaBan)
                {
                    return KetQua.ThatBai("Không thể thay đổi cấu trúc ghế vì phòng đang có suất chiếu đã bán vé cho khách!");
                }

                // Tự động sinh lại danh sách ghế mới
                GheService.TaoVaLuuGheChoPhong(maPhong, soHang, soCot);
            }

            // Đồng bộ tên phòng sang lịch chiếu
            foreach (var lc in DataManager.DanhSachLichChieu.Where(l => l.MaPhong == maPhong))
            {
                lc.TenPhong = phong.TenPhong;
            }

            DataManager.LuuPhongChieu();
            DataManager.Luu();

            return KetQua.ThanhCongKq($"Cập nhật phòng '{phong.TenPhong}' thành công.");
        }

        public static KetQua Xoa(int maPhong)
        {
            var phong = DataManager.DanhSachPhongChieu.FirstOrDefault(p => p.MaPhong == maPhong);
            if (phong == null)
                return KetQua.ThatBai($"Không tìm thấy phòng chiếu có mã {maPhong}.");

            // RÀNG BUỘC TOÀN VẸN: Kiểm tra nếu phòng đang có lịch chiếu
            int soSuatChieu = DataManager.DanhSachLichChieu.Count(l => l.MaPhong == maPhong);
            if (soSuatChieu > 0)
            {
                return KetQua.ThatBai($"Không thể xóa phòng '{phong.TenPhong}' vì đang có {soSuatChieu} suất chiếu được xếp ở phòng này. Hãy xóa hoặc đổi phòng cho các suất chiếu trước!");
            }

            // Xóa phòng
            DataManager.DanhSachPhongChieu.Remove(phong);
            DataManager.LuuPhongChieu();

            // Xóa toàn bộ ghế của phòng
            DataManager.DanhSachGhe.RemoveAll(g => g.MaPhong == maPhong);
            DataManager.LuuGhe();

            return KetQua.ThanhCongKq($"Đã xóa phòng '{phong.TenPhong}' cùng toàn bộ ghế của phòng.");
        }
    }
}
