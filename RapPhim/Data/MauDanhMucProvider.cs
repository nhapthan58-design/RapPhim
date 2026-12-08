using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// Default sample catalog used until Mạnh's movie/room database tables are connected.
    /// </summary>
    public class MauDanhMucProvider : IDanhMucProvider
    {
        private static readonly List<Phim> _phim = new()
        {
            new Phim { MaPhim = 1, TenPhim = "Avengers: Endgame", ThoiLuong = 181, TheLoai = "Hành động", DaoDien = "Anthony & Joe Russo", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 2, TenPhim = "Lat Mat 7", ThoiLuong = 132, TheLoai = "Hành động", DaoDien = "Lý Hải", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 3, TenPhim = "Mai", ThoiLuong = 131, TheLoai = "Drama", DaoDien = "Trấn Thành", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 4, TenPhim = "Doraemon: Nobita's Sky Utopia", ThoiLuong = 108, TheLoai = "Hoạt hình", DaoDien = "Kazuaki Imai", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 5, TenPhim = "Nha Ba Nu", ThoiLuong = 112, TheLoai = "Hài hước", DaoDien = "Trấn Thành", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 6, TenPhim = "Oppenheimer", ThoiLuong = 180, TheLoai = "Drama", DaoDien = "Christopher Nolan", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 7, TenPhim = "Spider-Man: Across the Spider-Verse", ThoiLuong = 140, TheLoai = "Hoạt hình", DaoDien = "Joaquim Dos Santos", TrangThai = "Đang chiếu" },
            new Phim { MaPhim = 8, TenPhim = "Dat Rung Phuong Nam", ThoiLuong = 110, TheLoai = "Phiêu lưu", DaoDien = "Nguyễn Quang Dũng", TrangThai = "Đang chiếu" }
        };

        private static readonly List<PhongChieu> _phong = new()
        {
            new PhongChieu { MaPhong = 1, TenPhong = "Room 1 - 2D", SoHang = 10, SoCot = 12, SoGhe = 120, LoaiPhong = "2D" },
            new PhongChieu { MaPhong = 2, TenPhong = "Room 2 - 3D", SoHang = 8, SoCot = 10, SoGhe = 80, LoaiPhong = "3D" },
            new PhongChieu { MaPhong = 3, TenPhong = "Room 3 - IMAX", SoHang = 10, SoCot = 20, SoGhe = 200, LoaiPhong = "IMAX" },
            new PhongChieu { MaPhong = 4, TenPhong = "Room 4 - VIP", SoHang = 5, SoCot = 8, SoGhe = 40, LoaiPhong = "VIP" },
            new PhongChieu { MaPhong = 5, TenPhong = "Room 5 - 2D", SoHang = 10, SoCot = 10, SoGhe = 100, LoaiPhong = "2D" }
        };

        public IReadOnlyList<Phim> LayDanhSachPhim() => _phim;
        public IReadOnlyList<PhongChieu> LayDanhSachPhong() => _phong;
    }
}
