-- =======================================================================
-- ĐỒ ÁN: HỆ THỐNG QUẢN LÝ RẠP CHIẾU PHIM (CINEMA MANAGEMENT SYSTEM)
-- THIẾT KẾ CƠ SỞ DỮ LIỆU & DỮ LIỆU MẪU (7 BẢNG QUAN HỆ)
-- Hệ quản trị CSDL: Microsoft SQL Server (Transact-SQL)
-- =======================================================================

USE master;
GO

-- 1. TẠO CƠ SỞ DỮ LIỆU QLRapPhim
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QLRapPhim')
BEGIN
    ALTER DATABASE QLRapPhim SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLRapPhim;
END
GO

CREATE DATABASE QLRapPhim;
GO

USE QLRapPhim;
GO

-- =======================================================================
-- 2. TẠO CÁC BẢNG DỮ LIỆU (7 BẢNG QUAN HỆ)
-- =======================================================================

-- -----------------------------------------------------------------------
-- BẢNG 1: NhanVien (Tài khoản, đăng nhập & phân quyền hệ thống)
-- -----------------------------------------------------------------------
CREATE TABLE NhanVien (
    MaNhanVien   INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap  NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau      NVARCHAR(255) NOT NULL,
    HoTen        NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(15)   NULL,
    Email        VARCHAR(100)  NULL,
    VaiTro       NVARCHAR(20)  NOT NULL DEFAULT N'NhanVien', -- 'QuanLy' hoặc 'NhanVien'
    TrangThai    NVARCHAR(20)  NOT NULL DEFAULT N'HoatDong'  -- 'HoatDong' hoặc 'Khoa'
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 2: Phim (Danh mục phim, thể loại, thời lượng, poster)
-- -----------------------------------------------------------------------
CREATE TABLE Phim (
    MaPhim       INT IDENTITY(1,1) PRIMARY KEY,
    TenPhim      NVARCHAR(200) NOT NULL,
    ThoiLuong    INT           NOT NULL CHECK (ThoiLuong > 0), -- Số phút
    TheLoai      NVARCHAR(100) NOT NULL,
    DaoDien      NVARCHAR(100) NULL,
    NgayKhoiChieu DATE         NULL,
    PosterPath   NVARCHAR(500) NULL,
    MoTa         NVARCHAR(MAX) NULL,
    TrangThai    NVARCHAR(50)  NOT NULL DEFAULT N'Đang chiếu' -- 'Đang chiếu', 'Sắp chiếu', 'Ngừng chiếu'
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 3: PhongChieu (Phòng chiếu, loại phòng & định nghĩa cấu trúc ghế)
-- -----------------------------------------------------------------------
CREATE TABLE PhongChieu (
    MaPhong      INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong     NVARCHAR(100) NOT NULL,
    LoaiPhong    NVARCHAR(50)  NOT NULL DEFAULT N'2D', -- '2D', '3D', 'IMAX', 'VIP'
    SoHang       INT           NOT NULL DEFAULT 8 CHECK (SoHang > 0 AND SoHang <= 26),
    SoCot        INT           NOT NULL DEFAULT 10 CHECK (SoCot > 0 AND SoCot <= 30),
    SoGhe        INT           NOT NULL CHECK (SoGhe > 0),
    TrangThai    NVARCHAR(50)  NOT NULL DEFAULT N'Hoạt động' -- 'Hoạt động', 'Bảo trì'
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 4: Ghe (Danh sách ghế ngồi theo từng phòng chiếu)
-- -----------------------------------------------------------------------
CREATE TABLE Ghe (
    MaGhe        INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong      INT           NOT NULL,
    TenGhe       VARCHAR(10)   NOT NULL, -- Ví dụ: A1, A2, B1, C5...
    HangGhe      VARCHAR(5)    NOT NULL, -- A, B, C, D...
    SoCot        INT           NOT NULL CHECK (SoCot > 0),
    LoaiGhe      NVARCHAR(50)  NOT NULL DEFAULT N'Thường', -- 'Thường', 'VIP', 'Đôi'
    GiaPhuThu    DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (GiaPhuThu >= 0),
    TrangThai    NVARCHAR(50)  NOT NULL DEFAULT N'Trống',  -- 'Trống', 'Bảo trì'
    CONSTRAINT FK_Ghe_PhongChieu FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong) ON DELETE CASCADE,
    CONSTRAINT UQ_Phong_TenGhe UNIQUE (MaPhong, TenGhe)
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 5: LichChieu (Lịch chiếu phim, khung giờ & kiểm tra xung đột phòng)
-- -----------------------------------------------------------------------
CREATE TABLE LichChieu (
    MaLichChieu  INT IDENTITY(1,1) PRIMARY KEY,
    MaPhim       INT           NOT NULL,
    MaPhong      INT           NOT NULL,
    GioBatDau    DATETIME      NOT NULL,
    GioKetThuc   DATETIME      NOT NULL,
    GiaVeGoc     DECIMAL(18,0) NOT NULL DEFAULT 75000 CHECK (GiaVeGoc >= 0),
    SoVeDaBan    INT           NOT NULL DEFAULT 0 CHECK (SoVeDaBan >= 0),
    CONSTRAINT FK_LichChieu_Phim FOREIGN KEY (MaPhim) REFERENCES Phim(MaPhim),
    CONSTRAINT FK_LichChieu_Phong FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong),
    CONSTRAINT CK_LichChieu_ThoiGian CHECK (GioKetThuc > GioBatDau)
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 6: HoaDon (Lưu thông tin giao dịch, thanh toán & doanh thu)
-- -----------------------------------------------------------------------
CREATE TABLE HoaDon (
    MaHoaDon     INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien   INT           NOT NULL,
    NgayLap      DATETIME      NOT NULL DEFAULT GETDATE(),
    TongTien     DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    PhuongThucTT NVARCHAR(50)  NOT NULL DEFAULT N'Tiền mặt', -- 'Tiền mặt', 'Chuyển khoản', 'Thẻ'
    GhiChu       NVARCHAR(255) NULL,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

-- -----------------------------------------------------------------------
-- BẢNG 7: Ve (Chi tiết vé bán cho từng ghế trong từng suất chiếu)
-- -----------------------------------------------------------------------
CREATE TABLE Ve (
    MaVe         INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon     INT           NOT NULL,
    MaLichChieu  INT           NOT NULL,
    MaGhe        INT           NOT NULL,
    GiaVe        DECIMAL(18,0) NOT NULL CHECK (GiaVe >= 0),
    NgayBan      DATETIME      NOT NULL DEFAULT GETDATE(),
    TrangThai    NVARCHAR(50)  NOT NULL DEFAULT N'Đã bán', -- 'Đã bán', 'Đã hủy'
    CONSTRAINT FK_Ve_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_Ve_LichChieu FOREIGN KEY (MaLichChieu) REFERENCES LichChieu(MaLichChieu),
    CONSTRAINT FK_Ve_Ghe FOREIGN KEY (MaGhe) REFERENCES Ghe(MaGhe),
    CONSTRAINT UQ_LichChieu_Ghe UNIQUE (MaLichChieu, MaGhe) -- Mỗi ghế chỉ được bán 1 lần trong 1 suất chiếu
);
GO

-- =======================================================================
-- 3. STORED PROCEDURE: TỰ ĐỘNG SINH DANH SÁCH GHẾ CHO PHÒNG CHIẾU
-- =======================================================================
CREATE OR ALTER PROCEDURE sp_SinhGheChoPhong
    @MaPhong INT,
    @SoHang  INT,
    @SoCot   INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Xóa các ghế cũ của phòng nếu có
    DELETE FROM Ghe WHERE MaPhong = @MaPhong;

    DECLARE @h INT = 1;
    DECLARE @c INT = 1;
    DECLARE @TenHang CHAR(1);
    DECLARE @TenGhe VARCHAR(10);
    DECLARE @LoaiGhe NVARCHAR(50);
    DECLARE @GiaPhuThu DECIMAL(18,0);

    -- Vòng lặp từng hàng (A, B, C, D...)
    WHILE @h <= @SoHang
    BEGIN
        SET @TenHang = CHAR(64 + @h); -- 65 là 'A', 66 là 'B'...
        SET @c = 1;

        WHILE @c <= @SoCot
        BEGIN
            SET @TenGhe = @TenHang + CAST(@c AS VARCHAR(5));

            -- Quy tắc phân loại ghế:
            -- Các hàng ở giữa (hàng 4 đến 6 hoặc từ 35% đến 75% số hàng) là VIP
            IF (@h >= 4 AND @h <= 6)
            BEGIN
                SET @LoaiGhe = N'VIP';
                SET @GiaPhuThu = 20000;
            END
            -- Hàng cuối cùng nếu có trên 6 hàng có thể đặt là ghế Đôi (Sweetbox)
            ELSE IF (@h = @SoHang AND @SoHang >= 6)
            BEGIN
                SET @LoaiGhe = N'Đôi';
                SET @GiaPhuThu = 40000;
            END
            ELSE
            BEGIN
                SET @LoaiGhe = N'Thường';
                SET @GiaPhuThu = 0;
            END

            INSERT INTO Ghe (MaPhong, TenGhe, HangGhe, SoCot, LoaiGhe, GiaPhuThu, TrangThai)
            VALUES (@MaPhong, @TenGhe, @TenHang, @c, @LoaiGhe, @GiaPhuThu, N'Trống');

            SET @c = @c + 1;
        END

        SET @h = @h + 1;
    END

    -- Cập nhật lại tổng số ghế thực tế trong bảng PhongChieu
    UPDATE PhongChieu
    SET SoGhe = @SoHang * @SoCot,
        SoHang = @SoHang,
        SoCot = @SoCot
    WHERE MaPhong = @MaPhong;
END;
GO

-- =======================================================================
-- 4. NHẬP DỮ LIỆU MẪU BAN ĐẦU (SAMPLE DATA)
-- =======================================================================

-- 4.1. Dữ liệu mẫu: Nhân viên
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (MaNhanVien, TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, VaiTro, TrangThai)
VALUES 
(1, 'admin', 'admin123', N'Nguyễn Văn Quản Lý', '0912345678', 'admin@rapphim.vn', N'QuanLy', N'HoatDong'),
(2, 'nhanvien1', '123456', N'Trần Thị Bán Vé', '0987654321', 'nhanvien1@rapphim.vn', N'NhanVien', N'HoatDong'),
(3, 'nhanvien2', '123456', N'Lê Hoàng Thu Ngân', '0933221100', 'nhanvien2@rapphim.vn', N'NhanVien', N'HoatDong');
SET IDENTITY_INSERT NhanVien OFF;
GO

-- 4.2. Dữ liệu mẫu: Phim
SET IDENTITY_INSERT Phim ON;
INSERT INTO Phim (MaPhim, TenPhim, ThoiLuong, TheLoai, DaoDien, NgayKhoiChieu, PosterPath, MoTa, TrangThai)
VALUES 
(1, N'Avengers: Endgame', 181, N'Hành động', N'Anthony & Joe Russo', '2024-04-26', 'avengers_endgame.jpg', N'Trận chiến vĩ đại nhất của các siêu anh hùng nhằm bảo vệ vũ trụ.', N'Đang chiếu'),
(2, N'Lật Mặt 7: Một Điều Ước', 132, N'Gia đình, Tâm lý', N'Lý Hải', '2024-04-26', 'lat_mat_7.jpg', N'Câu chuyện cảm động về tình mẹ con của bà Hai 73 tuổi và 5 người con.', N'Đang chiếu'),
(3, N'Mai', 131, N'Tâm lý, Tình cảm', N'Trấn Thành', '2024-02-10', 'mai.jpg', N'Cuộc đời nhiều sóng gió của Mai - người phụ nữ làm nghề massage trị liệu và mối tình với chàng nhạc công.', N'Đang chiếu'),
(4, N'Doraemon: Nobita và Bản Giao Hưởng Địa Cầu', 108, N'Hoạt hình', N'Imai Kazuaki', '2024-05-24', 'doraemon_music.jpg', N'Chuyến phiêu lưu âm nhạc kỳ thú của Doraemon và những người bạn để giải cứu Trái Đất.', N'Đang chiếu'),
(5, N'Nhà Bà Nữ', 112, N'Hài hước, Gia đình', N'Trấn Thành', '2023-01-22', 'nha_ba_nu.jpg', N'Bộ phim phản ánh những mâu thuẫn thế hệ trong gia đình ba thế hệ.', N'Đang chiếu'),
(6, N'Oppenheimer', 180, N'Lịch sử, Tâm lý', N'Christopher Nolan', '2023-08-11', 'oppenheimer.jpg', N'Tiểu sử của J. Robert Oppenheimer - nhà vật lý lý thuyết lãnh đạo dự án Manhattan.', N'Đang chiếu'),
(7, N'Spider-Man: Across the Spider-Verse', 140, N'Hoạt hình, Hành động', N'Joaquim Dos Santos', '2023-06-02', 'spiderman_spiderverse.jpg', N'Miles Morales bước vào đa vũ trụ và đối đầu với một hội Người Nhện bảo vệ dòng thời gian.', N'Đang chiếu'),
(8, N'Đất Rừng Phương Nam', 110, N'Phiêu lưu, Lịch sử', N'Nguyễn Quang Dũng', '2023-10-20', 'dat_rung_phuong_nam.jpg', N'Hành trình đi tìm cha đầy gian nan nhưng thắm đượm nghĩa tình người miền Tây của bé An.', N'Đang chiếu');
SET IDENTITY_INSERT Phim OFF;
GO

-- 4.3. Dữ liệu mẫu: Phòng chiếu
SET IDENTITY_INSERT PhongChieu ON;
INSERT INTO PhongChieu (MaPhong, TenPhong, LoaiPhong, SoHang, SoCot, SoGhe, TrangThai)
VALUES 
(1, N'Phòng 01 - 2D Standard', N'2D', 10, 12, 120, N'Hoạt động'),
(2, N'Phòng 02 - 3D RealD', N'3D', 8, 10, 80, N'Hoạt động'),
(3, N'Phòng 03 - IMAX Laser', N'IMAX', 10, 20, 200, N'Hoạt động'),
(4, N'Phòng 04 - VIP Premium', N'VIP', 5, 8, 40, N'Hoạt động'),
(5, N'Phòng 05 - 2D CineMax', N'2D', 10, 10, 100, N'Hoạt động');
SET IDENTITY_INSERT PhongChieu OFF;
GO

-- 4.4. Tự động sinh danh sách ghế cho 5 phòng chiếu bằng Stored Procedure
EXEC sp_SinhGheChoPhong @MaPhong = 1, @SoHang = 10, @SoCot = 12;
EXEC sp_SinhGheChoPhong @MaPhong = 2, @SoHang = 8,  @SoCot = 10;
EXEC sp_SinhGheChoPhong @MaPhong = 3, @SoHang = 10, @SoCot = 20;
EXEC sp_SinhGheChoPhong @MaPhong = 4, @SoHang = 5,  @SoCot = 8;
EXEC sp_SinhGheChoPhong @MaPhong = 5, @SoHang = 10, @SoCot = 10;
GO

-- 4.5. Dữ liệu mẫu: Lịch chiếu (cho ngày mai)
DECLARE @NgayMai DATE = DATEADD(DAY, 1, CAST(GETDATE() AS DATE));

SET IDENTITY_INSERT LichChieu ON;
INSERT INTO LichChieu (MaLichChieu, MaPhim, MaPhong, GioBatDau, GioKetThuc, GiaVeGoc, SoVeDaBan)
VALUES 
(1, 1, 1, DATEADD(HOUR, 9, CAST(@NgayMai AS DATETIME)), DATEADD(MINUTE, 181, DATEADD(HOUR, 9, CAST(@NgayMai AS DATETIME))), 80000, 25),
(2, 2, 1, DATEADD(HOUR, 13, CAST(@NgayMai AS DATETIME)), DATEADD(MINUTE, 132, DATEADD(HOUR, 13, CAST(@NgayMai AS DATETIME))), 75000, 0),
(3, 3, 2, DATEADD(HOUR, 10, CAST(@NgayMai AS DATETIME)), DATEADD(MINUTE, 131, DATEADD(HOUR, 10, CAST(@NgayMai AS DATETIME))), 90000, 0),
(4, 4, 3, DATEADD(HOUR, 14, CAST(@NgayMai AS DATETIME)), DATEADD(MINUTE, 108, DATEADD(HOUR, 14, CAST(@NgayMai AS DATETIME))), 120000, 0),
(5, 5, 2, DATEADD(HOUR, 15, CAST(@NgayMai AS DATETIME)), DATEADD(MINUTE, 112, DATEADD(HOUR, 15, CAST(@NgayMai AS DATETIME))), 90000, 0);
SET IDENTITY_INSERT LichChieu OFF;
GO

-- 4.6. Dữ liệu mẫu: Hóa đơn & Vé bán mẫu cho Suất chiếu 1
SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon (MaHoaDon, MaNhanVien, NgayLap, TongTien, PhuongThucTT, GhiChu)
VALUES 
(1, 2, GETDATE(), 180000, N'Tiền mặt', N'Khách mua 2 vé VIP'),
(2, 2, GETDATE(), 80000,  N'Chuyển khoản', N'Khách mua 1 vé thường');
SET IDENTITY_INSERT HoaDon OFF;
GO

-- Giả lập vé đã bán cho Suất chiếu 1 (Ghế D5, D6 là VIP phụ thu 20k -> 80k+20k=100k; Ghế A1 là Thường -> 80k)
DECLARE @GheD5 INT = (SELECT TOP 1 MaGhe FROM Ghe WHERE MaPhong = 1 AND TenGhe = 'D5');
DECLARE @GheD6 INT = (SELECT TOP 1 MaGhe FROM Ghe WHERE MaPhong = 1 AND TenGhe = 'D6');
DECLARE @GheA1 INT = (SELECT TOP 1 MaGhe FROM Ghe WHERE MaPhong = 1 AND TenGhe = 'A1');

SET IDENTITY_INSERT Ve ON;
INSERT INTO Ve (MaVe, MaHoaDon, MaLichChieu, MaGhe, GiaVe, NgayBan, TrangThai)
VALUES 
(1, 1, 1, @GheD5, 100000, GETDATE(), N'Đã bán'),
(2, 1, 1, @GheD6, 100000, GETDATE(), N'Đã bán'),
(3, 2, 1, @GheA1, 80000,  GETDATE(), N'Đã bán');
SET IDENTITY_INSERT Ve OFF;
GO

PRINT N'===================================================================';
PRINT N'ĐÃ KHỞI TẠO XONG CƠ SỞ DỮ LIỆU 7 BẢNG VÀ DỮ LIỆU MẪU CHO RẠP CHIẾU PHIM!';
PRINT N'===================================================================';
