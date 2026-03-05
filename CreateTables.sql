IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLySinhVienDB')
BEGIN
    CREATE DATABASE QuanLySinhVienDB;
    PRINT N'Đã tạo database QuanLySinhVienDB';
END
GO

USE QuanLySinhVienDB;
GO

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Diems')
    DROP TABLE Diems;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'SinhViens')
    DROP TABLE SinhViens;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'MonHocs')
    DROP TABLE MonHocs;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Lops')
    DROP TABLE Lops;
GO

CREATE TABLE Lops (
    MaLop INT PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL
);
PRINT N'Đã tạo bảng Lops';
GO

CREATE TABLE MonHocs (
    MaMon INT PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    SoTinChi INT NOT NULL DEFAULT 3
);
PRINT N'Đã tạo bảng MonHocs';
GO

CREATE TABLE SinhViens (
    MaSV INT PRIMARY KEY,
    TenSV NVARCHAR(100) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(10) NULL,
    DiaChi NVARCHAR(200) NULL,
    Email NVARCHAR(100) NULL,
    SDT NVARCHAR(20) NULL,
    MaLop INT NULL,
    CONSTRAINT FK_SinhViens_Lops FOREIGN KEY (MaLop) REFERENCES Lops(MaLop)
);
PRINT N'Đã tạo bảng SinhViens';
GO

CREATE TABLE Diems (
    MaDiem INT IDENTITY(1,1) PRIMARY KEY,
    MaSV INT NOT NULL,
    MaMon INT NOT NULL,
    DiemGK FLOAT NULL,
    DiemCK FLOAT NULL,
    CONSTRAINT FK_Diems_SinhViens FOREIGN KEY (MaSV) REFERENCES SinhViens(MaSV) ON DELETE CASCADE,
    CONSTRAINT FK_Diems_MonHocs FOREIGN KEY (MaMon) REFERENCES MonHocs(MaMon) ON DELETE CASCADE
);
PRINT N'Đã tạo bảng Diems';
GO

PRINT N'';
PRINT N'=== HOÀN THÀNH TẠO DATABASE ===';
PRINT N'Database: QuanLySinhVienDB';
PRINT N'Các bảng: Lops, MonHocs, SinhViens, Diems';
PRINT N'Tất cả bảng đều trống - người dùng tự nhập dữ liệu.';
