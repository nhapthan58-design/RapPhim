-- =======================================================================
-- PROJECT: CINEMA MANAGEMENT SYSTEM
-- DATABASE SCHEMA & SAMPLE DATA (7 RELATIONAL TABLES)
-- DBMS: Microsoft SQL Server (Transact-SQL)
-- =======================================================================

USE master;
GO

-- 1. CREATE DATABASE QLRapPhim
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
-- 2. CREATE TABLES (7 RELATIONAL TABLES)
-- =======================================================================

-- -----------------------------------------------------------------------
-- TABLE 1: NhanVien (Staff accounts, authentication & role-based access)
-- -----------------------------------------------------------------------
CREATE TABLE NhanVien (
    MaNhanVien    INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap   NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau       NVARCHAR(255) NOT NULL,
    HoTen         NVARCHAR(100) NOT NULL,
    SoDienThoai   VARCHAR(15)   NULL,
    Email         VARCHAR(100)  NULL,
    VaiTro        NVARCHAR(20)  NOT NULL DEFAULT N'NhanVien', -- 'QuanLy' or 'NhanVien'
    TrangThai     NVARCHAR(20)  NOT NULL DEFAULT N'HoatDong'  -- 'HoatDong' or 'Khoa'
);
GO

-- -----------------------------------------------------------------------
-- TABLE 2: Phim (Movie catalog, genres, duration, poster)
-- -----------------------------------------------------------------------
CREATE TABLE Phim (
    MaPhim        INT IDENTITY(1,1) PRIMARY KEY,
    TenPhim       NVARCHAR(200) NOT NULL,
    ThoiLuong     INT           NOT NULL CHECK (ThoiLuong > 0), -- Duration in minutes
    TheLoai       NVARCHAR(100) NOT NULL,
    DaoDien       NVARCHAR(100) NULL,
    NgayKhoiChieu DATE          NULL,
    PosterPath    NVARCHAR(500) NULL,
    MoTa          NVARCHAR(MAX) NULL,
    TrangThai     NVARCHAR(50)  NOT NULL DEFAULT N'Now Showing' -- 'Now Showing', 'Coming Soon', 'Stopped'
);
GO

-- -----------------------------------------------------------------------
-- TABLE 3: PhongChieu (Screening rooms, types & seat grid dimensions)
-- -----------------------------------------------------------------------
CREATE TABLE PhongChieu (
    MaPhong       INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong      NVARCHAR(100) NOT NULL,
    LoaiPhong     NVARCHAR(50)  NOT NULL DEFAULT N'2D', -- '2D', '3D', 'IMAX', 'VIP'
    SoHang        INT           NOT NULL DEFAULT 8 CHECK (SoHang > 0 AND SoHang <= 26),
    SoCot         INT           NOT NULL DEFAULT 10 CHECK (SoCot > 0 AND SoCot <= 30),
    SoGhe         INT           NOT NULL CHECK (SoGhe > 0),
    TrangThai     NVARCHAR(50)  NOT NULL DEFAULT N'Hoạt động' -- 'Hoạt động' (Active), 'Bảo trì' (Maintenance)
);
GO

-- -----------------------------------------------------------------------
-- TABLE 4: Ghe (Auto-generated seats per screening room)
-- -----------------------------------------------------------------------
CREATE TABLE Ghe (
    MaGhe         INT IDENTITY(1,1) PRIMARY KEY,
    MaPhong       INT           NOT NULL,
    TenGhe        VARCHAR(10)   NOT NULL, -- e.g., A1, A2, B1, C5...
    HangGhe       VARCHAR(5)    NOT NULL, -- A, B, C, D...
    SoCot         INT           NOT NULL CHECK (SoCot > 0),
    LoaiGhe       NVARCHAR(50)  NOT NULL DEFAULT N'Thường', -- 'Thường' (Standard), 'VIP', 'Đôi' (Couple)
    GiaPhuThu     DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (GiaPhuThu >= 0),
    TrangThai     NVARCHAR(50)  NOT NULL DEFAULT N'Trống',  -- 'Trống' (Available), 'Bảo trì' (Maintenance)
    CONSTRAINT FK_Ghe_PhongChieu FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong) ON DELETE CASCADE,
    CONSTRAINT UQ_Phong_TenGhe UNIQUE (MaPhong, TenGhe)
);
GO

-- -----------------------------------------------------------------------
-- TABLE 5: LichChieu (Showtimes, time slots & room conflict prevention)
-- -----------------------------------------------------------------------
CREATE TABLE LichChieu (
    MaLichChieu   INT IDENTITY(1,1) PRIMARY KEY,
    MaPhim        INT           NOT NULL,
    MaPhong       INT           NOT NULL,
    GioBatDau     DATETIME      NOT NULL,
    GioKetThuc    DATETIME      NOT NULL,
    GiaVeGoc      DECIMAL(18,0) NOT NULL DEFAULT 75000 CHECK (GiaVeGoc >= 0),
    SoVeDaBan     INT           NOT NULL DEFAULT 0 CHECK (SoVeDaBan >= 0),
    CONSTRAINT FK_LichChieu_Phim FOREIGN KEY (MaPhim) REFERENCES Phim(MaPhim),
    CONSTRAINT FK_LichChieu_Phong FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong),
    CONSTRAINT CK_LichChieu_ThoiGian CHECK (GioKetThuc > GioBatDau)
);
GO

-- -----------------------------------------------------------------------
-- TABLE 6: HoaDon (Invoices, payment methods & revenue tracking)
-- -----------------------------------------------------------------------
CREATE TABLE HoaDon (
    MaHoaDon      INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien    INT           NOT NULL,
    NgayLap       DATETIME      NOT NULL DEFAULT GETDATE(),
    TongTien      DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    PhuongThucTT  NVARCHAR(50)  NOT NULL DEFAULT N'Tiền mặt',
    GhiChu        NVARCHAR(255) NULL,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

-- -----------------------------------------------------------------------
-- TABLE 7: Ve (Sold ticket details per seat and showtime)
-- -----------------------------------------------------------------------
CREATE TABLE Ve (
    MaVe          INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon      INT           NOT NULL,
    MaLichChieu   INT           NOT NULL,
    MaGhe         INT           NOT NULL,
    GiaVe         DECIMAL(18,0) NOT NULL CHECK (GiaVe >= 0),
    NgayBan       DATETIME      NOT NULL DEFAULT GETDATE(),
    TrangThai     NVARCHAR(50)  NOT NULL DEFAULT N'Đã bán', -- 'Đã bán', 'Đã hủy'
    CONSTRAINT FK_Ve_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_Ve_LichChieu FOREIGN KEY (MaLichChieu) REFERENCES LichChieu(MaLichChieu),
    CONSTRAINT FK_Ve_Ghe FOREIGN KEY (MaGhe) REFERENCES Ghe(MaGhe),
    CONSTRAINT UQ_LichChieu_Ghe UNIQUE (MaLichChieu, MaGhe) -- Each seat can only be sold once per showtime
);
GO

-- =======================================================================
-- 3. STORED PROCEDURE: AUTO-GENERATE SEAT MATRIX FOR A SCREENING ROOM
-- =======================================================================
CREATE OR ALTER PROCEDURE sp_SinhGheChoPhong
    @MaPhong INT,
    @SoHang  INT,
    @SoCot   INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Remove existing seats for this room if any
    DELETE FROM Ghe WHERE MaPhong = @MaPhong;

    DECLARE @h INT = 1;
    DECLARE @c INT = 1;
    DECLARE @TenHang CHAR(1);
    DECLARE @TenGhe VARCHAR(10);
    DECLARE @LoaiGhe NVARCHAR(50);
    DECLARE @GiaPhuThu DECIMAL(18,0);

    -- Determine VIP row range (matches GheService.SinhDanhSachGhe)
    DECLARE @VipStart INT = CASE WHEN @SoHang <= 4 THEN CASE WHEN @SoHang / 2 < 1 THEN 1 ELSE @SoHang / 2 END
                                 ELSE CASE WHEN CEILING(@SoHang * 0.35) < 2 THEN 2 ELSE CAST(CEILING(@SoHang * 0.35) AS INT) END END;
    DECLARE @VipEnd   INT = CASE WHEN @SoHang <= 4 THEN @SoHang
                                 ELSE CASE WHEN CEILING(@SoHang * 0.75) > @SoHang - 1 THEN @SoHang - 1 ELSE CAST(CEILING(@SoHang * 0.75) AS INT) END END;

    -- Loop through each row (A, B, C, D...)
    WHILE @h <= @SoHang
    BEGIN
        SET @TenHang = CHAR(64 + @h); -- 65 = 'A', 66 = 'B'...
        SET @c = 1;

        WHILE @c <= @SoCot
        BEGIN
            SET @TenGhe = @TenHang + CAST(@c AS VARCHAR(5));

            -- Seat tier rules:
            -- Last row in large rooms (>= 6 rows): Couple seat (+40,000)
            -- Middle rows: VIP seat (+20,000)
            -- Remaining rows: Standard seat (0)
            IF (@h = @SoHang AND @SoHang >= 6)
            BEGIN
                SET @LoaiGhe = N'Đôi';
                SET @GiaPhuThu = 40000;
            END
            ELSE IF (@h >= @VipStart AND @h <= @VipEnd)
            BEGIN
                SET @LoaiGhe = N'VIP';
                SET @GiaPhuThu = 20000;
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

    -- Sync actual seat dimensions and total count in PhongChieu
    UPDATE PhongChieu
    SET SoGhe = @SoHang * @SoCot,
        SoHang = @SoHang,
        SoCot = @SoCot
    WHERE MaPhong = @MaPhong;
END;
GO

-- =======================================================================
-- 4. SEED INITIAL SAMPLE DATA
-- =======================================================================

-- 4.1. Sample Staff
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (MaNhanVien, TenDangNhap, MatKhau, HoTen, SoDienThoai, Email, VaiTro, TrangThai)
VALUES 
(1, 'admin', 'admin123', N'Cinema Manager', '0912345678', 'admin@cinema.local', N'QuanLy', N'HoatDong'),
(2, 'staff1', '123456', N'Alice Ticket Counter', '0987654321', 'staff1@cinema.local', N'NhanVien', N'HoatDong'),
(3, 'staff2', '123456', N'Bob Cashier', '0933221100', 'staff2@cinema.local', N'NhanVien', N'HoatDong');
SET IDENTITY_INSERT NhanVien OFF;
GO

-- 4.2. Sample Movies
SET IDENTITY_INSERT Phim ON;
INSERT INTO Phim (MaPhim, TenPhim, ThoiLuong, TheLoai, DaoDien, NgayKhoiChieu, PosterPath, MoTa, TrangThai)
VALUES 
(1, N'Avengers: Endgame', 181, N'Action', N'Anthony & Joe Russo', '2024-04-26', 'avengers_endgame.jpg', N'The Avengers assemble one final time to undo Thanos''s snap and restore balance to the universe.', N'Now Showing'),
(2, N'Face Off 7: One Wish', 132, N'Family', N'Ly Hai', '2024-04-26', 'face_off_7.jpg', N'A touching family story about 73-year-old Mrs. Hai and her five grown children.', N'Now Showing'),
(3, N'Mai', 131, N'Drama', N'Tran Thanh', '2024-02-10', 'mai.jpg', N'A poignant drama following Mai, a resilient woman navigating love and societal judgment.', N'Now Showing'),
(4, N'Doraemon: Nobita''s Earth Symphony', 108, N'Animation', N'Kazuaki Imai', '2024-05-24', 'doraemon_symphony.jpg', N'Doraemon and his friends embark on a musical adventure to save the Earth.', N'Now Showing'),
(5, N'The House of No Man', 112, N'Comedy', N'Tran Thanh', '2023-01-22', 'house_of_no_man.jpg', N'A comedic yet heartfelt look at generational conflicts inside a three-generation household.', N'Now Showing'),
(6, N'Oppenheimer', 180, N'History', N'Christopher Nolan', '2023-08-11', 'oppenheimer.jpg', N'The biography of theoretical physicist J. Robert Oppenheimer and his role in the Manhattan Project.', N'Now Showing'),
(7, N'Spider-Man: Across the Spider-Verse', 140, N'Animation', N'Joaquim Dos Santos', '2023-06-02', 'spiderman_spiderverse.jpg', N'Miles Morales catapults across the Multiverse and encounters a team of Spider-People.', N'Now Showing'),
(8, N'Song of the South', 110, N'Adventure', N'Nguyen Quang Dung', '2023-10-20', 'song_of_the_south.jpg', N'Young An journeys across the southern wetlands in search of his father.', N'Now Showing');
SET IDENTITY_INSERT Phim OFF;
GO

-- 4.3. Sample Screening Rooms
SET IDENTITY_INSERT PhongChieu ON;
INSERT INTO PhongChieu (MaPhong, TenPhong, LoaiPhong, SoHang, SoCot, SoGhe, TrangThai)
VALUES 
(1, N'Room 01 - 2D Standard', N'2D', 10, 12, 120, N'Hoạt động'),
(2, N'Room 02 - 3D RealD', N'3D', 8, 10, 80, N'Hoạt động'),
(3, N'Room 03 - IMAX Laser', N'IMAX', 10, 20, 200, N'Hoạt động'),
(4, N'Room 04 - VIP Premium', N'VIP', 5, 8, 40, N'Hoạt động'),
(5, N'Room 05 - 2D CineMax', N'2D', 10, 10, 100, N'Hoạt động');
SET IDENTITY_INSERT PhongChieu OFF;
GO

-- 4.4. Auto-generate seat matrix for all 5 screening rooms
EXEC sp_SinhGheChoPhong @MaPhong = 1, @SoHang = 10, @SoCot = 12;
EXEC sp_SinhGheChoPhong @MaPhong = 2, @SoHang = 8,  @SoCot = 10;
EXEC sp_SinhGheChoPhong @MaPhong = 3, @SoHang = 10, @SoCot = 20;
EXEC sp_SinhGheChoPhong @MaPhong = 4, @SoHang = 5,  @SoCot = 8;
EXEC sp_SinhGheChoPhong @MaPhong = 5, @SoHang = 10, @SoCot = 10;
GO

-- 4.5. Sample Showtimes (for tomorrow)
DECLARE @Tomorrow DATE = DATEADD(DAY, 1, CAST(GETDATE() AS DATE));

SET IDENTITY_INSERT LichChieu ON;
INSERT INTO LichChieu (MaLichChieu, MaPhim, MaPhong, GioBatDau, GioKetThuc, GiaVeGoc, SoVeDaBan)
VALUES 
(1, 1, 1, DATEADD(HOUR, 9,  CAST(@Tomorrow AS DATETIME)), DATEADD(MINUTE, 181, DATEADD(HOUR, 9,  CAST(@Tomorrow AS DATETIME))), 80000, 25),
(2, 2, 1, DATEADD(HOUR, 13, CAST(@Tomorrow AS DATETIME)), DATEADD(MINUTE, 132, DATEADD(HOUR, 13, CAST(@Tomorrow AS DATETIME))), 75000, 0),
(3, 3, 2, DATEADD(HOUR, 10, CAST(@Tomorrow AS DATETIME)), DATEADD(MINUTE, 131, DATEADD(HOUR, 10, CAST(@Tomorrow AS DATETIME))), 90000, 0),
(4, 4, 3, DATEADD(HOUR, 14, CAST(@Tomorrow AS DATETIME)), DATEADD(MINUTE, 108, DATEADD(HOUR, 14, CAST(@Tomorrow AS DATETIME))), 120000, 0),
(5, 5, 2, DATEADD(HOUR, 15, CAST(@Tomorrow AS DATETIME)), DATEADD(MINUTE, 112, DATEADD(HOUR, 15, CAST(@Tomorrow AS DATETIME))), 90000, 0);
SET IDENTITY_INSERT LichChieu OFF;
GO

-- 4.6. Sample Invoices & Sold Tickets for Showtime #1
SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon (MaHoaDon, MaNhanVien, NgayLap, TongTien, PhuongThucTT, GhiChu)
VALUES 
(1, 2, GETDATE(), 200000, N'Tiền mặt', N'Sample order: 2 VIP tickets'),
(2, 2, GETDATE(), 80000,  N'Chuyển khoản', N'Sample order: 1 Standard ticket');
SET IDENTITY_INSERT HoaDon OFF;
GO

-- Sample sold tickets for Showtime #1 (Seats D5, D6 are VIP +20k -> 100k each; Seat A1 is Standard -> 80k)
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
PRINT N'INITIALIZED 7-TABLE CINEMA DATABASE AND SAMPLE DATA SUCCESSFULLY!';
PRINT N'===================================================================';
