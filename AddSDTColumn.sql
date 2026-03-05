-- Thêm cột SDT vào bảng SinhViens
USE QuanLySinhVienDB;
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'SinhViens') AND name = 'SDT')
BEGIN
    ALTER TABLE SinhViens ADD SDT NVARCHAR(20) NULL;
    PRINT N'Đã thêm cột SDT vào bảng SinhViens';
END
ELSE
BEGIN
    PRINT N'Cột SDT đã tồn tại';
END
GO
