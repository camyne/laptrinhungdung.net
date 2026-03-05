USE QuanLySinhVienDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Lops')
BEGIN
    CREATE TABLE Lops (
        MaLop INT IDENTITY(1,1) PRIMARY KEY,
        TenLop NVARCHAR(100) NOT NULL
    );
    PRINT N'Đã tạo bảng Lops';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MonHocs')
BEGIN
    CREATE TABLE MonHocs (
        MaMon INT IDENTITY(1,1) PRIMARY KEY,
        TenMon NVARCHAR(100) NOT NULL,
        SoTinChi INT NOT NULL DEFAULT 3
    );
    PRINT N'Đã tạo bảng MonHocs';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Diems')
BEGIN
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
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('SinhViens') AND name = 'MaLop')
BEGIN
    ALTER TABLE SinhViens ADD MaLop INT NULL;
    PRINT N'Đã thêm cột MaLop vào bảng SinhViens';
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SinhViens_Lops')
BEGIN
    ALTER TABLE SinhViens 
    ADD CONSTRAINT FK_SinhViens_Lops FOREIGN KEY (MaLop) REFERENCES Lops(MaLop);
    PRINT N'Đã thêm Foreign Key FK_SinhViens_Lops';
END
GO

IF NOT EXISTS (SELECT * FROM Lops)
BEGIN
    INSERT INTO Lops (TenLop) VALUES 
        (N'CNTT01'),
        (N'CNTT02'),
        (N'KTPM01'),
        (N'KTPM02');
    PRINT N'Đã thêm dữ liệu mẫu cho bảng Lops';
END
GO

IF NOT EXISTS (SELECT * FROM MonHocs)
BEGIN
    INSERT INTO MonHocs (TenMon, SoTinChi) VALUES 
        (N'Lập trình C#', 3),
        (N'Cơ sở dữ liệu', 4),
        (N'Lập trình Web', 3),
        (N'Cấu trúc dữ liệu', 3),
        (N'Mạng máy tính', 3);
    PRINT N'Đã thêm dữ liệu mẫu cho bảng MonHocs';
END
GO

PRINT N'=== Hoàn thành tạo database ===';
