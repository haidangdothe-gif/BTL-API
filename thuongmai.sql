CREATE DATABASE thuongmaidientu ;
GO
USE thuongmaidientu;
GO

CREATE TABLE nguoidung (
id INT IDENTITY(1,1) PRIMARY KEY,
tendangnhap NVARCHAR(50) NOT NULL,
matkhau NVARCHAR(255) NOT NULL,
email NVARCHAR(100),
vaitro NVARCHAR(20) NOT NULL,
daxoa BIT DEFAULT 0
);

CREATE TABLE danhmuc (
id INT IDENTITY(1,1) PRIMARY KEY,
tendanhmuc NVARCHAR(100) NOT NULL,
madanhmuccha INT NULL,
daxoa BIT DEFAULT 0
);

CREATE TABLE sanpham (
id INT IDENTITY(1,1) PRIMARY KEY,
madanhmuc INT NOT NULL,
tensanpham NVARCHAR(255) NOT NULL,
mota NVARCHAR(MAX) ,
gia DECIMAL(18,2) NOT NULL,
daxoa BIT DEFAULT 0,
FOREIGN KEY (madanhmuc) REFERENCES danhmuc(id)
);

CREATE TABLE tonkho (
id INT IDENTITY(1,1) PRIMARY KEY,
masanpham INT NOT NULL,
soluong INT NOT NULL DEFAULT 0,
daxoa BIT DEFAULT 0,
FOREIGN KEY (masanpham) REFERENCES sanpham(id)
);

CREATE TABLE khuyenmai (
id INT IDENTITY(1,1) PRIMARY KEY,
magiamgia NVARCHAR(50) NOT NULL,
ngaybatdau DATETIME,
ngayketthuc DATETIME,
daxoa BIT DEFAULT 0
);

CREATE TABLE giohang(
id INT IDENTITY(1,1) PRIMARY KEY,
manguoidung INT NOT NULL,
masanpham INT NOT NULL,
soluong INT NOT NULL,
FOREIGN KEY (manguoidung) REFERENCES nguoidung(id),
FOREIGN KEY (masanpham) REFERENCES sanpham(id)
);

CREATE TABLE donhang(
id INT IDENTITY(1,1) PRIMARY KEY,
manguoidung INT NOT NULL,
makhuyenmai INT NULL,
tongtien DECIMAL(18,2) NOT NULL,
    trangthaidon NVARCHAR(50),
    trangthaigiao NVARCHAR(50), 
    daxoa BIT DEFAULT 0,
    FOREIGN KEY (manguoidung) REFERENCES nguoidung(id),
    FOREIGN KEY (makhuyenmai) REFERENCES khuyenmai(id)
);

CREATE TABLE chitietdonhang (
    id INT IDENTITY(1,1) PRIMARY KEY,
    madonhang INT NOT NULL,
    masanpham INT NOT NULL,
    soluong INT NOT NULL,
    dongia DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (madonhang) REFERENCES donhang(id),
    FOREIGN KEY (masanpham) REFERENCES sanpham(id)
);

CREATE TABLE thanhtoan (
    id INT IDENTITY(1,1) PRIMARY KEY,
    madonhang INT NOT NULL,
    phuongthucthanhtoan NVARCHAR(50), 
    trangthai NVARCHAR(50),
    FOREIGN KEY (madonhang) REFERENCES donhang(id)
);

CREATE TABLE danhgia (
    id INT IDENTITY(1,1) PRIMARY KEY,
    masanpham INT NOT NULL,
    manguoidung INT NOT NULL,
    sosao INT NOT NULL,
    binhluan NVARCHAR(MAX),
    daxoa BIT DEFAULT 0,
    FOREIGN KEY (masanpham) REFERENCES sanpham(id),
    FOREIGN KEY (manguoidung) REFERENCES nguoidung(id)
);

INSERT INTO nguoidung (tendangnhap, matkhau, email, vaitro) 
VALUES 
('admin', '123456', 'admin@utehy.edu.vn', 'Admin'),
('haidang', '123456', 'haidang@gmail.com', 'KhachHang'),
('nguyenvana', '123456', 'nva@gmail.com', 'NhanVien'),
('tranb', '123456', 'tranb@gmail.com', 'KhachHang'),
('lekhoac', '123456', 'lekhoac@gmail.com', 'KhachHang'),
('phamgia', '123456', 'phamgia@gmail.com', 'KhachHang'),
('hoangminh', '123456', 'hminh@gmail.com', 'NhanVien'),
('vungoc', '123456', 'vngoc@gmail.com', 'KhachHang'),
('doantuan', '123456', 'dtuan@gmail.com', 'KhachHang'),
('buitien', '123456', 'btien@gmail.com', 'KhachHang');





-- 1. TÀI KHOẢN (NGƯỜI DÙNG)

CREATE OR ALTER PROCEDURE sp_nguoidung_dangky
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(255),
    @Email NVARCHAR(100),
    @VaiTro NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM nguoidung WHERE tendangnhap = @TenDangNhap)
    BEGIN
        SELECT -1 AS Id; 
        RETURN;
    END
    INSERT INTO nguoidung (tendangnhap, matkhau, email, vaitro, daxoa)
    VALUES (@TenDangNhap, @MatKhau, @Email, @VaiTro, 0);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE sp_nguoidung_dangnhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, tendangnhap, email, vaitro FROM nguoidung 
    WHERE tendangnhap = @TenDangNhap AND matkhau = @MatKhau AND daxoa = 0;
END
GO

-- 2. DANH MỤC
CREATE OR ALTER PROCEDURE sp_danhmuc_tao
    @TenDanhMuc NVARCHAR(100),
    @MaDanhMucCha INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO danhmuc (tendanhmuc, madanhmuccha, daxoa) VALUES (@TenDanhMuc, @MaDanhMucCha, 0);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO

CREATE OR ALTER PROCEDURE sp_danhmuc_laytatca
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM danhmuc WHERE daxoa = 0;
END
GO

CREATE OR ALTER PROCEDURE sp_danhmuc_xoa
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE danhmuc SET daxoa = 1 WHERE id = @Id;
END
GO

-- 3. SẢN PHẨM & TỒN KHO (Phân trang chuẩn)
CREATE OR ALTER PROCEDURE sp_sanpham_tao
    @MaDanhMuc INT,
    @TenSanPham NVARCHAR(255),
    @MoTa NVARCHAR(MAX),
    @Gia DECIMAL(18,2),
    @SoLuongTonKho INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
        INSERT INTO sanpham (madanhmuc, tensanpham, mota, gia, daxoa)
        VALUES (@MaDanhMuc, @TenSanPham, @MoTa, @Gia, 0);
        DECLARE @SanPhamId INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO tonkho (masanpham, soluong, daxoa)
        VALUES (@SanPhamId, @SoLuongTonKho, 0);
    COMMIT TRANSACTION;
    SELECT @SanPhamId AS Id;
END
GO

CREATE OR ALTER PROCEDURE sp_sanpham_timkiem
    @TuKhoa NVARCHAR(200) = NULL,
    @TrangSo INT = 1,
    @SoLuongMotTrang INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @BoQua INT = (@TrangSo - 1) * @SoLuongMotTrang;
    
    SELECT sp.id, sp.tensanpham, sp.gia, dm.tendanhmuc, tk.soluong
    FROM sanpham sp
    JOIN danhmuc dm ON sp.madanhmuc = dm.id
    JOIN tonkho tk ON tk.masanpham = sp.id
    WHERE sp.daxoa = 0 
      AND (@TuKhoa IS NULL OR sp.tensanpham LIKE '%' + @TuKhoa + '%')
    ORDER BY sp.id DESC
    OFFSET @BoQua ROWS FETCH NEXT @SoLuongMotTrang ROWS ONLY;
END
GO

-- ==========================================
-- 4. GIỎ HÀNG
-- ==========================================
CREATE OR ALTER PROCEDURE sp_giohang_them
    @MaNguoiDung INT,
    @MaSanPham INT,
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM giohang WHERE manguoidung = @MaNguoiDung AND masanpham = @MaSanPham)
    BEGIN
        UPDATE giohang SET soluong = soluong + @SoLuong 
        WHERE manguoidung = @MaNguoiDung AND masanpham = @MaSanPham;
    END
    ELSE
    BEGIN
        INSERT INTO giohang (manguoidung, masanpham, soluong)
        VALUES (@MaNguoiDung, @MaSanPham, @SoLuong);
    END
END
GO

CREATE OR ALTER PROCEDURE sp_giohang_laytheonguoidung
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT gh.id, gh.masanpham, sp.tensanpham, sp.gia, gh.soluong, (sp.gia * gh.soluong) AS ThanhTien
    FROM giohang gh
    JOIN sanpham sp ON gh.masanpham = sp.id
    WHERE gh.manguoidung = @MaNguoiDung;
END
GO

-- Stored Procedure này sẽ lấy toàn bộ đồ trong giỏ hàng để tạo thành Đơn hàng
CREATE OR ALTER PROCEDURE sp_donhang_dathang
    @MaNguoiDung INT,
    @MaKhuyenMai INT = NULL,
    @PhuongThucThanhToan NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    
    -- Tính tổng tiền từ giỏ hàng
    DECLARE @TongTien DECIMAL(18,2);
    SELECT @TongTien = SUM(sp.gia * gh.soluong)
    FROM giohang gh JOIN sanpham sp ON gh.masanpham = sp.id
    WHERE gh.manguoidung = @MaNguoiDung;

    IF ISNULL(@TongTien, 0) = 0 
    BEGIN
        SELECT -1 AS Id; 
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO donhang (manguoidung, makhuyenmai, tongtien, trangthaidon, trangthaigiao, daxoa)
        VALUES (@MaNguoiDung, @MaKhuyenMai, @TongTien, 'ChoDuyet', 'ChuaGiao', 0);
        
        DECLARE @MaDonHang INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO chitietdonhang (madonhang, masanpham, soluong, dongia)
        SELECT @MaDonHang, gh.masanpham, gh.soluong, sp.gia
        FROM giohang gh JOIN sanpham sp ON gh.masanpham = sp.id
        WHERE gh.manguoidung = @MaNguoiDung;

        UPDATE tk
        SET tk.soluong = tk.soluong - gh.soluong
        FROM tonkho tk
        JOIN giohang gh ON tk.masanpham = gh.masanpham
        WHERE gh.manguoidung = @MaNguoiDung;

        INSERT INTO thanhtoan (madonhang, phuongthucthanhtoan, trangthai)
        VALUES (@MaDonHang, @PhuongThucThanhToan, 'ChuaThanhToan');

        DELETE FROM giohang WHERE manguoidung = @MaNguoiDung;

        COMMIT TRANSACTION;
        SELECT @MaDonHang AS Id;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO



PRINT N'Bắt đầu tạo dữ liệu mẫu...';

IF NOT EXISTS (SELECT 1 FROM khuyenmai)
BEGIN
    INSERT INTO khuyenmai (magiamgia, ngaybatdau, ngayketthuc, daxoa) VALUES 
    ('GIAM10K', GETDATE(), DATEADD(day, 30, GETDATE()), 0),
    ('FREESHIP', GETDATE(), DATEADD(day, 15, GETDATE()), 0),
    ('SALESAPSAN', GETDATE(), DATEADD(day, 7, GETDATE()), 0);
END


IF NOT EXISTS (SELECT 1 FROM danhmuc)
BEGIN
    INSERT INTO danhmuc (tendanhmuc, madanhmuccha, daxoa) VALUES 
    (N'Thời trang Nam', NULL, 0),
    (N'Thời trang Nữ', NULL, 0),
    (N'Điện thoại & Phụ kiện', NULL, 0),
    (N'Máy tính & Laptop', NULL, 0),
    (N'Thiết bị điện gia dụng', NULL, 0);
END

-- 3. Sinh 2000 Sản phẩm mẫu và Tồn kho bằng Vòng lặp WHILE
IF (SELECT COUNT(*) FROM sanpham) < 2000
BEGIN
    DECLARE @i INT = 1;
    DECLARE @MaDanhMucRanDom INT;
    DECLARE @GiaNgauNhien DECIMAL(18,2);
    
    SET NOCOUNT ON;
    
    WHILE @i <= 2000
    BEGIN
        SET @MaDanhMucRanDom = (ABS(CHECKSUM(NEWID())) % 5) + 1; 
        SET @GiaNgauNhien = (ABS(CHECKSUM(NEWID())) % 4950000) + 50000; 
        
        INSERT INTO sanpham (madanhmuc, tensanpham, mota, gia, daxoa)
        VALUES (
            @MaDanhMucRanDom, 
            N'Sản phẩm cao cấp mã số ' + CAST(@i AS NVARCHAR(10)), 
            N'Đây là mô tả tự động cho sản phẩm ' + CAST(@i AS NVARCHAR(10)) + N'. Chất lượng tuyệt vời, độ bền cao.',
            @GiaNgauNhien, 
            0
        );
        
        DECLARE @NewSP INT = SCOPE_IDENTITY();
        INSERT INTO tonkho (masanpham, soluong, daxoa)
        VALUES (@NewSP, 100, 0);
        
        SET @i = @i + 1;
    END
    PRINT N'Đã tạo thành công 2000 sản phẩm và tồn kho!';
END
GO