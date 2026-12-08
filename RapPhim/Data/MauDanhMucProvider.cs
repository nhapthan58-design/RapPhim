using RapPhim.Models;

namespace RapPhim.Data
{
    /// <summary>
    /// Default sample catalog used when SQL Server is not configured.
    /// </summary>
    public class MauDanhMucProvider : IDanhMucProvider
    {
        private static readonly List<Phim> _phim = new()
        {
            new Phim { MaPhim = 1, TenPhim = "Avengers: Endgame", ThoiLuong = 181, TheLoai = "Action", DaoDien = "Anthony & Joe Russo", PosterPath = "avengers_endgame.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 2, TenPhim = "Face Off 7: One Wish", ThoiLuong = 132, TheLoai = "Family", DaoDien = "Ly Hai", PosterPath = "face_off_7.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 3, TenPhim = "Mai", ThoiLuong = 131, TheLoai = "Drama", DaoDien = "Tran Thanh", PosterPath = "mai.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 4, TenPhim = "Doraemon: Nobita's Earth Symphony", ThoiLuong = 108, TheLoai = "Animation", DaoDien = "Kazuaki Imai", PosterPath = "doraemon_symphony.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 5, TenPhim = "The House of No Man", ThoiLuong = 112, TheLoai = "Comedy", DaoDien = "Tran Thanh", PosterPath = "house_of_no_man.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 6, TenPhim = "Oppenheimer", ThoiLuong = 180, TheLoai = "History", DaoDien = "Christopher Nolan", PosterPath = "oppenheimer.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 7, TenPhim = "Spider-Man: Across the Spider-Verse", ThoiLuong = 140, TheLoai = "Animation", DaoDien = "Joaquim Dos Santos", PosterPath = "spiderman_spiderverse.jpg", TrangThai = "Now Showing" },
            new Phim { MaPhim = 8, TenPhim = "Song of the South", ThoiLuong = 110, TheLoai = "Adventure", DaoDien = "Nguyen Quang Dung", PosterPath = "song_of_the_south.jpg", TrangThai = "Now Showing" }
        };

        private static readonly List<PhongChieu> _phong = new()
        {
            new PhongChieu { MaPhong = 1, TenPhong = "Room 1 - 2D", SoHang = 10, SoCot = 12, SoGhe = 120, LoaiPhong = "2D", TrangThai = "Hoạt động" },
            new PhongChieu { MaPhong = 2, TenPhong = "Room 2 - 3D", SoHang = 8, SoCot = 10, SoGhe = 80, LoaiPhong = "3D", TrangThai = "Hoạt động" },
            new PhongChieu { MaPhong = 3, TenPhong = "Room 3 - IMAX", SoHang = 10, SoCot = 20, SoGhe = 200, LoaiPhong = "IMAX", TrangThai = "Hoạt động" },
            new PhongChieu { MaPhong = 4, TenPhong = "Room 4 - VIP", SoHang = 5, SoCot = 8, SoGhe = 40, LoaiPhong = "VIP", TrangThai = "Hoạt động" },
            new PhongChieu { MaPhong = 5, TenPhong = "Room 5 - 2D", SoHang = 10, SoCot = 10, SoGhe = 100, LoaiPhong = "2D", TrangThai = "Hoạt động" }
        };

        public IReadOnlyList<Phim> LayDanhSachPhim() => _phim;
        public IReadOnlyList<PhongChieu> LayDanhSachPhong() => _phong;
    }
}
