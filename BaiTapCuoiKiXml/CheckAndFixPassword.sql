-- Script kiểm tra và sửa mật khẩu admin
USE baicuoiki;
GO

-- 1. Kiểm tra dữ liệu hiện tại trong bảng Admins
SELECT 
    AdminID,
    Username,
    PasswordHash,
    LEN(PasswordHash) AS PasswordLength,
    FullName,
    Email,
    Role
FROM Admins;
GO

-- 2. Kiểm tra mật khẩu có khoảng trắng thừa không
SELECT 
    Username,
    PasswordHash,
    '[' + PasswordHash + ']' AS PasswordWithBrackets, -- Hiển thị khoảng trắng
    LEN(PasswordHash) AS Length,
    ASCII(LEFT(PasswordHash, 1)) AS FirstCharASCII,
    ASCII(RIGHT(PasswordHash, 1)) AS LastCharASCII
FROM Admins
WHERE Username = 'admin';
GO

-- 3. Cập nhật lại mật khẩu (nếu cần)
-- Xóa và tạo lại admin với mật khẩu đúng
DELETE FROM Admins WHERE Username = 'admin';
GO

INSERT INTO Admins (Username, PasswordHash, FullName, Email, Role)
VALUES ('admin', '123456', N'Quản trị viên hệ thống', 'admin@example.com', 'SUPER_ADMIN');
GO

-- 4. Kiểm tra lại sau khi cập nhật
SELECT 
    AdminID,
    Username,
    PasswordHash,
    LEN(PasswordHash) AS PasswordLength,
    FullName,
    Role
FROM Admins
WHERE Username = 'admin';
GO

