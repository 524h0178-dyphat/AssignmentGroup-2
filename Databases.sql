-- 1. TẠO DATABASE
CREATE DATABASE SE_Assignment2DB;
GO

-- 2. CHUYỂN HƯỚNG SỬ DỤNG DATABASE VỪA TẠO
USE SE_Assignment2DB;
GO

-- 3. TẠO CÁC BẢNG (TABLES)
-- Tạo bảng Users
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    UserName VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(255) NOT NULL,
    Email VARCHAR(100),
    IsLocked BIT DEFAULT 0
);

-- Tạo bảng Item
CREATE TABLE Item (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    Size VARCHAR(20),
    Price DECIMAL(18, 2) NOT NULL
);

-- Tạo bảng Agent
CREATE TABLE Agent (
    AgentID INT IDENTITY(1,1) PRIMARY KEY,
    AgentName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255)
);

-- Tạo bảng Order 
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATETIME DEFAULT GETDATE(),
    AgentID INT FOREIGN KEY REFERENCES Agent(AgentID)
);

-- Tạo bảng OrderDetail
CREATE TABLE OrderDetail (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    ItemID INT FOREIGN KEY REFERENCES Item(ItemID),
    Quantity INT NOT NULL,
    UnitAmount DECIMAL(18, 2) NOT NULL
);
GO

-- 4. CHÈN DỮ LIỆU MẪU (15-30 dòng)
-- Thêm Users 
INSERT INTO Users (UserName, Password, Email, IsLocked) VALUES 
('admin', 'admin123', 'admin@tdtu.edu.vn', 0),
('phatpham', 'phat123', 'phat@gmail.com', 0),
('vinhhung', 'hung123', 'hung@gmail.com', 0),
('hoaan', 'an123', 'an@gmail.com', 0);

-- Thêm 15 Items 
INSERT INTO Item (ItemName, Size, Price) VALUES 
('Laptop Dell XPS 15', '15 inch', 1500.00), ('MacBook Pro M3', '14 inch', 2000.00),
('Bàn phím cơ Keychron K8', 'TKL', 80.00), ('Chuột Logitech MX Master 3', 'Standard', 99.00),
('Màn hình LG UltraGear', '27 inch', 350.00), ('RAM Corsair Vengeance 16GB', 'DDR5', 75.00),
('Ổ cứng SSD Samsung 980', '1TB', 120.00), ('Card đồ họa RTX 4060', 'Standard', 400.00),
('Tai nghe Sony WH-1000XM5', 'Over-ear', 350.00), ('Micro thu âm Rode NT1', 'Standard', 200.00),
('Webcam Logitech C920', '1080p', 70.00), ('Đế tản nhiệt Cooler Master', '15-17 inch', 30.00),
('Cáp HDMI Ugreen 2m', '2m', 10.00), ('Balo chống sốc Tomtoc', '15 inch', 50.00),
('USB Kingston DataTraveler', '64GB', 15.00);

-- Thêm 15 Agents 
INSERT INTO Agent (AgentName, Address) VALUES 
(N'Đại lý Vĩnh Hưng', N'Quận 7, TP.HCM'), (N'Đại lý Hòa An', N'Quận 4, TP.HCM'),
(N'GearVN Cống Quỳnh', N'Quận 1, TP.HCM'), (N'Phong Vũ Nguyễn Thị Minh Khai', N'Quận 3, TP.HCM'),
(N'Hacom Chi nhánh Nam', N'Quận 10, TP.HCM'), (N'MemoryZone', N'Quận 5, TP.HCM'),
(N'An Phát PC', N'Quận Tân Bình, TP.HCM'), (N'Tin học Ngôi Sao', N'Quận Bình Thạnh, TP.HCM'),
(N'Laptop Vàng', N'Quận Phú Nhuận, TP.HCM'), (N'CellphoneS Nguyễn Thái Học', N'Quận 1, TP.HCM'),
(N'FPT Shop Huỳnh Tấn Phát', N'Quận 7, TP.HCM'), (N'Thế Giới Di Động', N'Quận 8, TP.HCM'),
(N'Hoàng Hà Mobile', N'Quận Gò Vấp, TP.HCM'), (N'Bạch Long Mobile', N'Quận 11, TP.HCM'),
(N'ShopIT Thủ Đức', N'TP. Thủ Đức');

-- Thêm 5 Orders mẫu
INSERT INTO Orders (OrderDate, AgentID) VALUES 
('2026-04-20 08:30:00', 1), ('2026-04-21 10:15:00', 2), 
('2026-04-22 14:20:00', 3), ('2026-04-23 09:00:00', 1), 
('2026-04-23 11:45:00', 4);

-- Thêm OrderDetails tương ứng
INSERT INTO OrderDetail (OrderID, ItemID, Quantity, UnitAmount) VALUES 
(1, 1, 2, 1500.00), (1, 3, 5, 80.00),    
(2, 2, 1, 2000.00), (2, 4, 2, 99.00),    
(3, 5, 10, 350.00),                      
(4, 8, 3, 400.00), (4, 6, 6, 75.00),     
(5, 15, 20, 15.00);                      
GO