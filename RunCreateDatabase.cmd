@echo off
chcp 65001 >nul
echo ========================================
echo  TẠO DATABASE QUẢN LÝ SINH VIÊN
echo ========================================
echo.

echo Đang kết nối đến SQL Server LocalDB...
sqlcmd -S "(localdb)\MSSQLLocalDB" -i "CreateTables.sql" -o "result.txt"

if %errorlevel% == 0 (
    echo.
    echo ✓ Tạo database thành công!
    echo Xem chi tiết trong file result.txt
) else (
    echo.
    echo ✗ Có lỗi xảy ra!
    echo Vui lòng kiểm tra:
    echo   1. SQL Server LocalDB đã được cài đặt
    echo   2. Chạy file này với quyền Administrator
)

echo.
pause
