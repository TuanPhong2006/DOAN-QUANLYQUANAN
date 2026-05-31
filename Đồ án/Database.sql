--========================================================
-- ĐỔI TÊN DATABASE
--========================================================

CREATE DATABASE QLQuanAn;
GO

USE QLQuanAn;
GO

--========================================================
-- 1. BẢNG tblDanhMuc
--========================================================

CREATE TABLE tblDanhMuc (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(MAX) NULL
);
GO

--========================================================
-- 2. BẢNG tblSanPham
--========================================================

CREATE TABLE tblSanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham NVARCHAR(100) NOT NULL,
    MaDanhMuc INT NOT NULL,
    GiaNhap INT NOT NULL,
    GiaBan INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong >= 0),
    MoTa NVARCHAR(MAX) NULL,

    CONSTRAINT FK_tblSanPham_tblDanhMuc
    FOREIGN KEY(MaDanhMuc)
    REFERENCES dbo.tblDanhMuc(MaDanhMuc)
);
GO

--========================================================
-- 3. BẢNG tblNhaCungCap
--========================================================

CREATE TABLE tblNhaCungCap (
    MaNhaCungCap INT IDENTITY(1,1) PRIMARY KEY,
    TenCongTy NVARCHAR(200) NOT NULL,
    NguoiLienLac NVARCHAR(200) NULL,
    DiaChi NVARCHAR(300) NULL,
    DienThoai INT NULL,
    Email NVARCHAR(300) NULL,
    MoTa NVARCHAR(MAX) NULL
);
GO

--========================================================
-- 4. BẢNG tblCungCap
--========================================================

CREATE TABLE tblCungCap (
    MaCungCap INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    MaNhaCungCap INT NOT NULL,
    NgayNhap DATETIME NOT NULL,
    SoLuong INT NOT NULL,

    CONSTRAINT FK_tblCungCap_tblSanPham
    FOREIGN KEY(MaSanPham)
    REFERENCES dbo.tblSanPham(MaSanPham),

    CONSTRAINT FK_tblCungCap_tblNhaCungCap
    FOREIGN KEY(MaNhaCungCap)
    REFERENCES dbo.tblNhaCungCap(MaNhaCungCap)
);
GO

--========================================================
-- 5. BẢNG tblNhanVien
--========================================================

CREATE TABLE tblNhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTenNhanVien NVARCHAR(200) NOT NULL,
    TenDangNhap NVARCHAR(50) NOT NULL,
    MatKhau NVARCHAR(100) NOT NULL,
    MaQuyen NVARCHAR(50) NOT NULL,
    SoDienThoai NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
    TrangThai INT NOT NULL DEFAULT 1,
    MoTa NVARCHAR(MAX) NULL,
    LuongTheoGio DECIMAL(18,2) NOT NULL DEFAULT 0
);
GO

--========================================================
-- 6. BẢNG tblBanAn
--========================================================

CREATE TABLE tblBanAn (
    MaBanAn INT IDENTITY(1,1) PRIMARY KEY,
    SoBan NVARCHAR(20) NOT NULL,
    SucChua INT NOT NULL,
    TrangThai INT NOT NULL DEFAULT 0
);
GO

--========================================================
-- THÊM DỮ LIỆU BÀN ĂN
--========================================================

INSERT INTO tblBanAn (SoBan, SucChua, TrangThai)
VALUES 
(N'Bàn 01', 4, 0),
(N'Bàn 02', 6, 0),
(N'Bàn 03', 2, 0),
(N'Bàn 04', 8, 0),
(N'Bàn 05', 4, 0),
(N'Bàn 06', 4, 0),
(N'Bàn 07', 6, 0),
(N'Bàn 08', 2, 0),
(N'Bàn 09', 8, 0),
(N'Bàn 10', 4, 0);
GO

--========================================================
-- 7. BẢNG tblCaLam
--========================================================

CREATE TABLE tblCaLam (
    MaCaLam INT IDENTITY(1,1) PRIMARY KEY,
    TenCaLam NVARCHAR(50) NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    MoTa NVARCHAR(MAX) NULL
);
GO

--========================================================
-- 8. BẢNG tblLichLamViec
--========================================================

CREATE TABLE tblLichLamViec (
    MaLichLamViec INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    MaCaLam INT NOT NULL,
    Ngay DATE NOT NULL,
    SoGioLamViec DECIMAL(5,2) NOT NULL,
    MoTa NVARCHAR(MAX) NULL,

    CONSTRAINT FK_tblLichLamViec_tblNhanVien
    FOREIGN KEY(MaNhanVien)
    REFERENCES dbo.tblNhanVien(MaNhanVien),

    CONSTRAINT FK_tblLichLamViec_tblCaLam
    FOREIGN KEY(MaCaLam)
    REFERENCES dbo.tblCaLam(MaCaLam)
);
GO

--========================================================
-- 9. BẢNG tblBangLuong
--========================================================

CREATE TABLE tblBangLuong (
    MaLuong INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    ThangNam CHAR(7) NOT NULL,
    LuongCoBan DECIMAL(18,2) NOT NULL,
    PhuCap DECIMAL(18,2) NOT NULL,
    Thuong DECIMAL(18,2) NOT NULL,
    TongLuong DECIMAL(18,2) NOT NULL,
    MoTa NVARCHAR(MAX) NULL,

    CONSTRAINT FK_tblBangLuong_tblNhanVien
    FOREIGN KEY(MaNhanVien)
    REFERENCES dbo.tblNhanVien(MaNhanVien)
);
GO

--========================================================
-- 10. BẢNG tblDatCho
--========================================================

CREATE TABLE tblDatCho (
    MaDatCho INT IDENTITY(1,1) PRIMARY KEY,
    MaBanAn INT NOT NULL,
    NgayGio DATETIME NOT NULL,

    CONSTRAINT FK_tblDatCho_tblBanAn
    FOREIGN KEY(MaBanAn)
    REFERENCES dbo.tblBanAn(MaBanAn)
);
GO

--========================================================
-- 11. BẢNG tblDonHang
--========================================================

CREATE TABLE tblDonHang (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaBanAn INT NULL,
    NgayGioDatHang DATETIME NOT NULL,
    TrangThai INT NOT NULL DEFAULT 0,
    TongTien DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_tblDonHang_tblBanAn
    FOREIGN KEY(MaBanAn)
    REFERENCES dbo.tblBanAn(MaBanAn)
);
GO

--========================================================
-- 12. BẢNG tblChiTietDon
--========================================================

CREATE TABLE tblChiTietDon (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL,
    MoTa NVARCHAR(MAX) NULL,

    CONSTRAINT FK_tblChiTietDon_tblDonHang
    FOREIGN KEY(MaDonHang)
    REFERENCES dbo.tblDonHang(MaDonHang),

    CONSTRAINT FK_tblChiTietDon_tblSanPham
    FOREIGN KEY(MaSanPham)
    REFERENCES dbo.tblSanPham(MaSanPham)
);
GO

--========================================================
-- 13. BẢNG tblThanhToan
--========================================================

CREATE TABLE tblThanhToan (
    MaThanhToan INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL,
    NgayGioThanhToan DATETIME NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_tblThanhToan_tblDonHang
    FOREIGN KEY(MaDonHang)
    REFERENCES dbo.tblDonHang(MaDonHang)
);
GO

--========================================================
-- THÊM NHIỀU DỮ LIỆU CHO QLQuanAn
--========================================================

USE QLQuanAn;
GO


--========================================================
-- THÊM NHÂN VIÊN
--========================================================

INSERT INTO tblNhanVien
(HoTenNhanVien,TenDangNhap,MatKhau,MaQuyen,SoDienThoai,Email,TrangThai,MoTa)
VALUES

(N'Nguyễn Văn An','admin','123',1,'0901111111','admin@gmail.com',1,N'Quản lý'),
(N'Trần Quốc Bảo','bao','123',2,'0901111112','bao@gmail.com',1,N'Phục vụ'),
(N'Lê Minh Tâm','tam','123',2,'0901111113','tam@gmail.com',1,N'Đầu bếp'),
(N'Đỗ Hoàng Nam','nam','123',2,'0901111114','nam@gmail.com',1,N'Pha chế'),
(N'Phạm Gia Huy','huy','123',2,'0901111115','huy@gmail.com',1,N'Bảo vệ'),
(N'Ngô Thanh Bình','binh','123',2,'0901111116','binh@gmail.com',1,N'Thu ngân'),
(N'Bùi Thị Lan','lan','123',2,'0901111117','lan@gmail.com',1,N'Phục vụ'),
(N'Hoàng Minh Đức','duc','123',2,'0901111118','duc@gmail.com',1,N'Đầu bếp')
GO

--========================================================
-- THÊM DANH MỤC
--========================================================

INSERT INTO tblDanhMuc(TenDanhMuc,MoTa)
VALUES
(N'Cơm',N'Món cơm'),
(N'Nước uống',N'Nước giải khát'),
(N'Lẩu',N'Món lẩu'),
(N'Tráng miệng',N'Món ngọt'),
(N'Đồ ăn nhanh',N'Fast food'),
(N'Hải sản',N'Món hải sản');
GO

--========================================================
-- THÊM NHÀ CUNG CẤP
--========================================================

INSERT INTO tblNhaCungCap
(TenCongTy,NguoiLienLac,DiaChi,DienThoai,Email,MoTa)
VALUES
(N'Công ty Hải Sản A',N'Nguyễn Hải',N'Đà Nẵng',111111111,'a@gmail.com',N'Hải sản'),
(N'Công ty Nước Ngọt B',N'Trần Bình',N'Hà Nội',222222222,'b@gmail.com',N'Nước ngọt'),
(N'Công ty Rau Sạch C',N'Lê Cường',N'Hải Phòng',333333333,'c@gmail.com',N'Rau sạch'),
(N'Công ty Thực Phẩm D',N'Phạm Dũng',N'HCM',444444444,'d@gmail.com',N'Thực phẩm'),
(N'Công ty Đồ Uống E',N'Hoàng Em',N'Cần Thơ',555555555,'e@gmail.com',N'Đồ uống');
GO

--========================================================
-- THÊM SẢN PHẨM
--========================================================

INSERT INTO tblSanPham
(TenSanPham,MaDanhMuc,GiaNhap,GiaBan,SoLuong,MoTa)
VALUES

-- CƠM
(N'Cơm rang dưa bò',1,40000,70000,100,N'Cơm'),
(N'Cơm gà',1,35000,65000,120,N'Cơm'),
(N'Cơm sườn',1,45000,75000,90,N'Cơm'),
(N'Cơm bò lúc lắc',1,60000,95000,70,N'Cơm'),

-- NƯỚC
(N'Coca Cola',2,8000,20000,300,N'Nước'),
(N'Pepsi',2,8000,20000,300,N'Nước'),
(N'7Up',2,8000,20000,300,N'Nước'),
(N'Trà đào',2,12000,35000,200,N'Trà'),
(N'Trà chanh',2,10000,30000,250,N'Trà'),
(N'Cà phê sữa',2,12000,35000,150,N'Cafe'),
(N'Cà phê đen',2,10000,30000,180,N'Cafe'),
(N'Sinh tố bơ',2,15000,45000,120,N'Sinh tố'),

-- LẨU
(N'Lẩu thái',3,180000,320000,40,N'Lẩu'),
(N'Lẩu bò',3,170000,300000,35,N'Lẩu'),
(N'Lẩu hải sản',3,220000,400000,30,N'Lẩu'),

-- TRÁNG MIỆNG
(N'Kem vani',4,10000,25000,100,N'Kem'),
(N'Bánh flan',4,8000,22000,120,N'Flan'),
(N'Tiramisu',4,20000,50000,80,N'Bánh'),

-- FAST FOOD
(N'Pizza hải sản',5,90000,150000,60,N'Pizza'),
(N'Gà rán',5,50000,90000,100,N'Gà'),
(N'Khoai tây chiên',5,15000,40000,200,N'Khoai'),

(N'Nước ép táo', 5, 20000, 30000, 1000, N'Nước'),
(N'Nước ép cam', 5, 22000, 32000, 900, N'Nước'),
(N'Nước ép dưa hấu', 5, 25000, 35000, 800, N'Nước'),
(N'Nước ép nho', 5, 30000, 40000, 600, N'Nước'),
(N'Nước ép carrot', 5, 27000, 37000, 700, N'Nước');

GO





