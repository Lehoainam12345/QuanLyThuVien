-- Chạy một lần trong SSMS. Không ghi đè cơ sở dữ liệu đã tồn tại.
IF DB_ID(N'QuanLyThuVien') IS NULL CREATE DATABASE QuanLyThuVien;
GO
USE QuanLyThuVien;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF OBJECT_ID(N'dbo.TheLoai', N'U') IS NULL
CREATE TABLE dbo.TheLoai (
    MaTL varchar(12) NOT NULL,
    TenTL nvarchar(100) NOT NULL,
    CONSTRAINT PK_TheLoai PRIMARY KEY (MaTL)
);
IF OBJECT_ID(N'dbo.Sach', N'U') IS NULL
CREATE TABLE dbo.Sach (
    MaSach varchar(12) NOT NULL,
    TenSach nvarchar(200) NOT NULL,
    TacGia nvarchar(100) NOT NULL,
    NhaXB nvarchar(100) NOT NULL,
    NamXB int NOT NULL,
    MaTL varchar(12) NOT NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_Sach PRIMARY KEY (MaSach),
    CONSTRAINT FK_Sach_MaTL FOREIGN KEY (MaTL) REFERENCES dbo.TheLoai(MaTL),
    CHECK (NamXB BETWEEN 1000 AND 2100),
    CHECK (SoLuong BETWEEN 0 AND 100000)
);
IF OBJECT_ID(N'dbo.DocGia', N'U') IS NULL
CREATE TABLE dbo.DocGia (
    MaDG varchar(12) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    Lop nvarchar(100) NOT NULL,
    SDT varchar(11) NOT NULL,
    CONSTRAINT PK_DocGia PRIMARY KEY (MaDG)
);
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
CREATE TABLE dbo.NhanVien (
    MaNV varchar(12) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    SDT varchar(11) NOT NULL,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV)
);
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
CREATE TABLE dbo.TaiKhoan (
    MaNV varchar(12) NOT NULL,
    Salt varchar(24) NOT NULL,
    MatKhauHash varchar(44) NOT NULL,
    Quyen varchar(10) NOT NULL,
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (MaNV),
    CONSTRAINT FK_TaiKhoan_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CHECK (Quyen IN ('Admin','ThuThu'))
);
IF OBJECT_ID(N'dbo.TaiKhoanDocGia', N'U') IS NULL
CREATE TABLE dbo.TaiKhoanDocGia (
    MaDG varchar(12) NOT NULL,
    Salt varchar(24) NOT NULL,
    MatKhauHash varchar(44) NOT NULL,
    CONSTRAINT PK_TaiKhoanDocGia PRIMARY KEY (MaDG),
    CONSTRAINT FK_TaiKhoanDocGia_MaDG FOREIGN KEY (MaDG) REFERENCES dbo.DocGia(MaDG)
);
IF OBJECT_ID(N'dbo.PhieuMuon', N'U') IS NULL
CREATE TABLE dbo.PhieuMuon (
    MaPM varchar(12) NOT NULL,
    MaDG varchar(12) NOT NULL,
    MaNV varchar(12) NOT NULL,
    NgayMuon date NOT NULL,
    HanTra date NOT NULL,
    NgayTra date NULL,
    CONSTRAINT PK_PhieuMuon PRIMARY KEY (MaPM),
    CONSTRAINT FK_PhieuMuon_MaDG FOREIGN KEY (MaDG) REFERENCES dbo.DocGia(MaDG),
    CONSTRAINT FK_PhieuMuon_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CHECK (HanTra >= NgayMuon AND (NgayTra IS NULL OR NgayTra >= NgayMuon))
);
IF OBJECT_ID(N'dbo.ChiTietPhieuMuon', N'U') IS NULL
CREATE TABLE dbo.ChiTietPhieuMuon (
    MaPM varchar(12) NOT NULL,
    MaSach varchar(12) NOT NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_ChiTietPhieuMuon PRIMARY KEY (MaPM, MaSach),
    CONSTRAINT FK_ChiTietPhieuMuon_MaPM FOREIGN KEY (MaPM) REFERENCES dbo.PhieuMuon(MaPM),
    CONSTRAINT FK_ChiTietPhieuMuon_MaSach FOREIGN KEY (MaSach) REFERENCES dbo.Sach(MaSach),
    CHECK (SoLuong BETWEEN 1 AND 100000)
);
COMMIT;
GO
-- Dữ liệu mẫu: chỉ nạp khi cả 8 bảng đều trống.
IF NOT EXISTS (SELECT 1 FROM dbo.TheLoai) AND NOT EXISTS (SELECT 1 FROM dbo.Sach) AND NOT EXISTS (SELECT 1 FROM dbo.DocGia) AND NOT EXISTS (SELECT 1 FROM dbo.NhanVien) AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan) AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanDocGia) AND NOT EXISTS (SELECT 1 FROM dbo.PhieuMuon) AND NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuMuon)
BEGIN
    BEGIN TRAN;
    INSERT INTO dbo.TheLoai (MaTL, TenTL) VALUES
        (N'TL001', N'Công nghệ thông tin'),
        (N'TL002', N'Kinh tế'),
        (N'TL003', N'Văn học'),
        (N'TL004', N'Khoa học'),
        (N'TL005', N'Ngoại ngữ');
    INSERT INTO dbo.Sach (MaSach, TenSach, TacGia, NhaXB, NamXB, MaTL, SoLuong) VALUES
        (N'S001', N'Giáo trình Công nghệ XML', N'Nhóm tác giả', N'NXB Giáo dục', 2024, N'TL001', 12),
        (N'S002', N'Cơ sở dữ liệu', N'Nhóm tác giả', N'NXB Đại học Quốc gia', 2023, N'TL001', 10),
        (N'S003', N'Lập trình hướng đối tượng', N'Nhóm tác giả', N'NXB Khoa học và Kỹ thuật', 2022, N'TL001', 15),
        (N'S004', N'Kinh tế học đại cương', N'Nhóm tác giả', N'NXB Lao động', 2021, N'TL002', 8),
        (N'S005', N'Dế mèn phiêu lưu ký', N'Tô Hoài', N'NXB Kim Đồng', 2020, N'TL003', 6),
        (N'S006', N'Vật lý đại cương', N'Nhóm tác giả', N'NXB Giáo dục', 2022, N'TL004', 9),
        (N'S007', N'Tiếng Anh giao tiếp', N'Nhóm tác giả', N'NXB Tổng hợp', 2024, N'TL005', 14),
        (N'S008', N'Thiết kế Web', N'Nhóm tác giả', N'NXB Thông tin và Truyền thông', 2023, N'TL001', 7);
    INSERT INTO dbo.DocGia (MaDG, HoTen, Lop, SDT) VALUES
        (N'DG001', N'Trần Minh Anh', N'24IT1', N'0900000001'),
        (N'DG002', N'Lê Hoàng Nam', N'24IT2', N'0900000002'),
        (N'DG003', N'Phạm Thanh Hà', N'25IT1', N'0900000003'),
        (N'DG004', N'Võ Minh Khang', N'25IT2', N'0900000004'),
        (N'DG005', N'Nguyễn Thảo Vy', N'24IT1', N'0900000005');
    INSERT INTO dbo.NhanVien (MaNV, HoTen, SDT) VALUES
        (N'NV001', N'Quản trị thư viện', N'0900000011'),
        (N'NV002', N'Thủ thư minh họa', N'0900000012');
    INSERT INTO dbo.TaiKhoan (MaNV, Salt, MatKhauHash, Quyen) VALUES
        (N'NV001', N'u7pbftOuySr9BHZPtYcygw==', N'9zWVJ1iTcebpkipxtiVBtsOVchpkOjFcEh3GJws59ag=', N'Admin'),
        (N'NV002', N'+/HaJKoqCq6LlhfKnqc3rg==', N'EamzWkpQkb9nkENdQ3ksGV6tutAVP2SpUHGAzwVUp8c=', N'ThuThu');
    INSERT INTO dbo.TaiKhoanDocGia (MaDG, Salt, MatKhauHash) VALUES
        (N'DG001', N'dPtM6oenUNL6k2OcCtarYA==', N'wm26r7qH+AD0EvdBmmQF+wIlcuJuM6hdkZa+gYiogTQ='),
        (N'DG002', N'CImxbi1wGazU9C1FRpFueA==', N'36n8sn2krGu5hQ3/Ybcc0fWVWRU+MpekIDfktTJWNyA=');
    INSERT INTO dbo.PhieuMuon (MaPM, MaDG, MaNV, NgayMuon, HanTra, NgayTra) VALUES
        (N'PM001', N'DG001', N'NV002', N'2026-11-01', N'2026-11-15', N'2026-11-12'),
        (N'PM002', N'DG002', N'NV002', N'2026-11-20', N'2026-12-04', NULL),
        (N'PM003', N'DG003', N'NV001', N'2026-12-01', N'2026-12-15', NULL);
    INSERT INTO dbo.ChiTietPhieuMuon (MaPM, MaSach, SoLuong) VALUES
        (N'PM001', N'S001', 1),
        (N'PM001', N'S005', 1),
        (N'PM002', N'S002', 2),
        (N'PM003', N'S001', 1),
        (N'PM003', N'S007', 1);
    COMMIT;
END;
GO
