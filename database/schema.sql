-- Coffee Shop Chain Management System

USE master;
GO

IF DB_ID('CoffeeShopChainDB') IS NOT NULL
BEGIN
    ALTER DATABASE CoffeeShopChainDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CoffeeShopChainDB;
END
GO

CREATE DATABASE CoffeeShopChainDB;
GO

USE CoffeeShopChainDB;
GO

-- 1) Users table
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    UserType NVARCHAR(20) NOT NULL CHECK (UserType IN ('SuperAdmin', 'Admin', 'Customer')),
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Pending', 'Active', 'Suspended')),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- 2) Shops table
CREATE TABLE Shops (
    ShopId INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId INT NOT NULL,
    ShopName NVARCHAR(100) NOT NULL UNIQUE,
    Location NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Pending', 'Active', 'Suspended')),
    CONSTRAINT FK_Shops_Users FOREIGN KEY (OwnerId) REFERENCES Users(UserId)
);

-- 3) Products table
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ShopId INT NOT NULL,
    Name NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL CHECK (Price > 0),
    Stock INT NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    MinStock INT NOT NULL DEFAULT 5 CHECK (MinStock >= 0),
    Description NVARCHAR(500) NULL,
    ImagePath NVARCHAR(255) NULL,
    CONSTRAINT FK_Products_Shops FOREIGN KEY (ShopId) REFERENCES Shops(ShopId)
);

-- 4) Cart table
CREATE TABLE Cart (
    CartId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    AddedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Cart_Users FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    CONSTRAINT FK_Cart_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- 5) Orders table
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(10, 2) NOT NULL CHECK (TotalAmount >= 0),
    PaymentMethod NVARCHAR(30) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Completed' CHECK (Status IN ('Pending', 'Completed', 'Cancelled')),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (CustomerId) REFERENCES Users(UserId)
);

-- 6) OrderItems table
CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10, 2) NOT NULL CHECK (UnitPrice > 0),
    Subtotal DECIMAL(10, 2) NOT NULL CHECK (Subtotal >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- 7) Reviews table
CREATE TABLE Reviews (
    ReviewId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    ProductId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(500) NULL,
    ReviewDate DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (CustomerId) REFERENCES Users(UserId),
    CONSTRAINT FK_Reviews_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);

-- 8) Offers table
CREATE TABLE Offers (
    OfferId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    DiscountPercent INT NOT NULL CHECK (DiscountPercent BETWEEN 1 AND 90),
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    CONSTRAINT FK_Offers_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId),
    CONSTRAINT CK_Offers_Dates CHECK (EndDate >= StartDate)
);
GO

-- Sample Users
INSERT INTO Users (FullName, Email, Password, Phone, Address, UserType, Status)
VALUES
    ('System Super Admin', 'superadmin@coffee.com', '123456', '01711000001', 'Kuril, Dhaka', 'SuperAdmin', 'Active'),
    ('Rahim Uddin', 'uttara@coffee.com', '123456', '01711000002', 'Sector 7, Uttara, Dhaka', 'Admin', 'Active'),
    ('Karim Ahmed', 'banani@coffee.com', '123456', '01711000003', 'Road 11, Banani, Dhaka', 'Admin', 'Active'),
    ('Tariq Hasan', 'dhanmondi@coffee.com', '123456', '01711000004', 'Road 27, Dhanmondi, Dhaka', 'Admin', 'Active'),
    ('Nusrat Jahan', 'customer1@coffee.com', '123456', '01811000005', 'Bashundhara R/A, Dhaka', 'Customer', 'Active'),
    ('Tanvir Hossain', 'customer2@coffee.com', '123456', '01811000006', 'Mirpur 10, Dhaka', 'Customer', 'Active'),
    ('Sadia Islam', 'customer3@coffee.com', '123456', '01811000007', 'Gulshan 2, Dhaka', 'Customer', 'Active'),
    ('Mahmudul Alam', 'mirpur@coffee.com', '123456', '01711000008', 'Mirpur 1, Dhaka', 'Admin', 'Active'),
    ('Demo Delete Owner', 'tempadmin@coffee.com', '123456', '01711000009', 'Mohakhali, Dhaka', 'Admin', 'Active'),
    ('Farhan Kabir', 'gulshan@coffee.com', '123456', '01711000010', 'Gulshan 1, Dhaka', 'Admin', 'Pending');

-- Sample Shops
INSERT INTO Shops (OwnerId, ShopName, Location, Address, Phone, Status)
VALUES
    (2, 'Bean & Brew - Uttara Branch', 'Uttara', 'House 14, Road 7, Sector 7, Uttara, Dhaka', '01711000002', 'Active'),
    (3, 'Bean & Brew - Banani Branch', 'Banani', 'Plot 32, Road 11, Banani, Dhaka', '01711000003', 'Active'),
    (4, 'Bean & Brew - Dhanmondi Branch', 'Dhanmondi', 'House 8, Road 27, Dhanmondi, Dhaka', '01711000004', 'Active'),
    (8, 'Bean & Brew - Mirpur Branch', 'Mirpur', 'Plot 5, Section 1, Mirpur, Dhaka', '01711000008', 'Active'),
    (10, 'Bean & Brew - Gulshan Branch', 'Gulshan', 'Plot 19, Avenue 1, Gulshan 1, Dhaka', '01711000010', 'Pending');

-- Sample Products
INSERT INTO Products (ShopId, Name, Category, Price, Stock, MinStock, Description, ImagePath)
VALUES
    (1, 'Classic Espresso', 'Hot Coffee', 180.00, 45, 10, 'Rich single-origin double shot espresso.', 'images/espresso.jpg'),
    (1, 'Caramel Latte', 'Hot Coffee', 320.00, 4, 10, 'Steamed milk with espresso and buttery caramel syrup.', 'images/caramel_latte.jpg'),
    (1, 'Iced Mocha', 'Iced Coffee', 350.00, 25, 8, 'Chilled espresso blended with dark chocolate and milk.', 'images/iced_mocha.jpg'),
    (1, 'Chocolate Croissant', 'Pastry', 220.00, 0, 8, 'Flaky French butter croissant filled with dark chocolate.', 'images/croissant.jpg'),
    (2, 'Hazelnut Cappuccino', 'Hot Coffee', 310.00, 30, 10, 'Foamy cappuccino infused with roasted hazelnut syrup.', 'images/cappuccino.jpg'),
    (2, 'Iced Vanilla Latte', 'Iced Coffee', 340.00, 3, 10, 'Smooth cold espresso latte with Madagascar vanilla.', 'images/vanilla_latte.jpg'),
    (2, 'Blueberry Muffin', 'Pastry', 190.00, 20, 5, 'Freshly baked soft muffin loaded with blueberries.', 'images/muffin.jpg'),
    (3, 'House Cold Brew', 'Iced Coffee', 290.00, 15, 5, '18-hour slow-steeped cold brew coffee over ice.', 'images/cold_brew.jpg'),
    (3, 'Classic Americano', 'Hot Coffee', 160.00, 2, 10, 'Double espresso shots topped with hot filtered water.', 'images/americano.jpg');

-- Sample Cart
INSERT INTO Cart (CustomerId, ProductId, Quantity, AddedDate)
VALUES
    (5, 1, 2, '2026-12-15 09:15:00'),
    (5, 3, 1, '2026-12-15 09:18:00'),
    (6, 5, 2, '2026-12-15 10:05:00'),
    (7, 7, 3, '2026-12-15 11:20:00');

-- Sample Orders
INSERT INTO Orders (CustomerId, OrderDate, TotalAmount, PaymentMethod, Status)
VALUES
    (5, '2026-12-10 10:30:00', 710.00, 'bKash', 'Completed'),
    (6, '2026-12-12 15:45:00', 810.00, 'Card', 'Completed'),
    (7, '2026-12-14 18:15:00', 610.00, 'Cash', 'Completed'),
    (5, '2026-12-15 11:00:00', 340.00, 'Nagad', 'Pending');

-- Sample OrderItems
INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal)
VALUES
    (1, 1, 2, 180.00, 360.00),
    (1, 3, 1, 350.00, 350.00),
    (2, 5, 2, 310.00, 620.00),
    (2, 7, 1, 190.00, 190.00),
    (3, 2, 1, 320.00, 320.00),
    (3, 8, 1, 290.00, 290.00),
    (4, 6, 1, 340.00, 340.00);

-- Sample Reviews
INSERT INTO Reviews (CustomerId, ProductId, Rating, Comment, ReviewDate)
VALUES
    (5, 1, 5, 'Best espresso in Uttara! Rich aroma and quick service.', '2026-12-11 12:00:00'),
    (6, 3, 4, 'Loved the Iced Mocha, chocolate balance was great.', '2026-12-12 14:20:00'),
    (7, 5, 5, 'Hazelnut Cappuccino at Banani branch was warm and delicious.', '2026-12-13 17:10:00'),
    (5, 8, 2, 'Cold brew was watery and served lukewarm.', '2026-12-14 19:30:00'),
    (6, 9, 1, 'Very slow service and burnt bitter coffee taste.', '2026-12-15 10:45:00');

-- Sample Offers
INSERT INTO Offers (ProductId, DiscountPercent, StartDate, EndDate)
VALUES
    (2, 15, '2026-12-01', '2027-03-31'),
    (3, 20, '2026-12-10', '2027-02-28'),
    (5, 10, '2026-11-15', '2027-06-30'),
    (7, 25, '2026-10-01', '2026-10-31');
GO

-- Feature 1: Login and role routing
SELECT u.UserId, u.FullName, u.Email, u.UserType, u.Status, s.ShopId, s.ShopName
FROM Users u
LEFT JOIN Shops s ON u.UserId = s.OwnerId
WHERE u.Email = 'uttara@coffee.com'
    AND u.Password = '123456'
    AND u.Status = 'Active';

-- Feature 2: Filter products by price range
SELECT p.ProductId, p.Name AS ProductName, p.Category, p.Price, p.Stock, s.ShopName
FROM Products p
INNER JOIN Shops s ON p.ShopId = s.ShopId
WHERE p.Price BETWEEN 150.00 AND 320.00
    AND s.Status = 'Active'
ORDER BY p.Price ASC;

-- Feature 3: Filter products by category and availability
SELECT p.ProductId, p.Name AS ProductName, p.Category, p.Price, p.Stock, s.ShopName
FROM Products p
INNER JOIN Shops s ON p.ShopId = s.ShopId
WHERE p.Category = 'Hot Coffee'
    AND p.Stock > 0
    AND s.Status = 'Active'
ORDER BY p.Name ASC;

-- Feature 4: Search products by keyword
SELECT p.ProductId, p.Name AS ProductName, p.Category, p.Price, p.Stock, s.ShopName
FROM Products p
INNER JOIN Shops s ON p.ShopId = s.ShopId
WHERE (p.Name LIKE '%Latte%' OR p.Description LIKE '%Latte%')
    AND s.Status = 'Active';

-- Feature 5: Cart add, delete, and view total
INSERT INTO Cart (CustomerId, ProductId, Quantity)
VALUES (6, 3, 1);

DELETE FROM Cart
WHERE CustomerId = 6 AND ProductId = 3;

SELECT
    c.CartId,
    p.Name AS ProductName,
    p.Price AS UnitPrice,
    c.Quantity,
    (p.Price * c.Quantity) AS LineSubtotal
FROM Cart c
INNER JOIN Products p ON c.ProductId = p.ProductId
WHERE c.CustomerId = 5;

SELECT ISNULL(SUM(p.Price * c.Quantity), 0.00) AS CartTotalAmount
FROM Cart c
INNER JOIN Products p ON c.ProductId = p.ProductId
WHERE c.CustomerId = 5;

-- Feature 6: Checkout order and update stock
BEGIN TRANSACTION;

INSERT INTO Orders (CustomerId, TotalAmount, PaymentMethod, Status)
VALUES (6, 180.00, 'Cash', 'Completed');

DECLARE @NewOrderId INT = CAST(SCOPE_IDENTITY() AS INT);

INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal)
VALUES (@NewOrderId, 1, 1, 180.00, 180.00);

UPDATE Products
SET Stock = Stock - 1
WHERE ProductId = 1 AND Stock >= 1;

COMMIT TRANSACTION;

-- Feature 7: Total shop earnings grouped by shop
SELECT
    s.ShopId,
    s.ShopName,
    COUNT(DISTINCT o.OrderId) AS TotalOrders,
    SUM(oi.Quantity) AS TotalUnitsSold,
    ISNULL(SUM(oi.Subtotal), 0.00) AS TotalEarnings
FROM Shops s
INNER JOIN Products p ON s.ShopId = p.ShopId
INNER JOIN OrderItems oi ON p.ProductId = oi.ProductId
INNER JOIN Orders o ON oi.OrderId = o.OrderId
WHERE o.Status = 'Completed'
    AND s.ShopId = 1
GROUP BY s.ShopId, s.ShopName;

SELECT
    s.ShopId,
    s.ShopName,
    COUNT(DISTINCT o.OrderId) AS TotalOrders,
    ISNULL(SUM(oi.Subtotal), 0.00) AS TotalEarnings
FROM Shops s
LEFT JOIN Products p ON s.ShopId = p.ShopId
LEFT JOIN OrderItems oi ON p.ProductId = oi.ProductId
LEFT JOIN Orders o ON oi.OrderId = o.OrderId AND o.Status = 'Completed'
GROUP BY s.ShopId, s.ShopName
ORDER BY TotalEarnings DESC;

-- Feature 8: Low stock alert by shop
SELECT ProductId, ShopId, Name AS ProductName, Category, Stock, MinStock, (MinStock - Stock) AS UnitsNeeded
FROM Products
WHERE ShopId = 1
    AND Stock < MinStock
ORDER BY Stock ASC;

-- Feature 9: Product reviews with customer name
SELECT r.ReviewId, p.Name AS ProductName, s.ShopName, u.FullName AS CustomerName, r.Rating, r.Comment, r.ReviewDate
FROM Reviews r
INNER JOIN Users u ON r.CustomerId = u.UserId
INNER JOIN Products p ON r.ProductId = p.ProductId
INNER JOIN Shops s ON p.ShopId = s.ShopId
ORDER BY r.ReviewDate DESC;

-- Feature 10: Low-rated shops below 2.5 rating
SELECT
    s.ShopId,
    s.ShopName,
    u.FullName AS OwnerName,
    u.Email AS OwnerEmail,
    COUNT(r.ReviewId) AS ReviewCount,
    CAST(ROUND(AVG(CAST(r.Rating AS DECIMAL(10, 2))), 2) AS DECIMAL(10, 2)) AS AverageRating
FROM Shops s
INNER JOIN Users u ON s.OwnerId = u.UserId
INNER JOIN Products p ON s.ShopId = p.ShopId
INNER JOIN Reviews r ON p.ProductId = r.ProductId
GROUP BY s.ShopId, s.ShopName, u.FullName, u.Email
HAVING AVG(CAST(r.Rating AS DECIMAL(10, 2))) < 2.5;

-- Feature 11: Suspend or delete shop owner
UPDATE Users
SET Status = 'Suspended'
WHERE UserId = 8 AND UserType = 'Admin';

UPDATE Shops
SET Status = 'Suspended'
WHERE OwnerId = 8;

DELETE FROM Shops
WHERE OwnerId = 9;

DELETE FROM Users
WHERE UserId = 9 AND UserType = 'Admin';

-- Feature 12: Active discount offers today
SELECT
    o.OfferId,
    s.ShopName,
    p.ProductId,
    p.Name AS ProductName,
    p.Price AS OriginalPrice,
    o.DiscountPercent,
    CAST(ROUND(p.Price - (p.Price * o.DiscountPercent / 100.0), 2) AS DECIMAL(10, 2)) AS DiscountedPrice,
    o.StartDate,
    o.EndDate
FROM Offers o
INNER JOIN Products p ON o.ProductId = p.ProductId
INNER JOIN Shops s ON p.ShopId = s.ShopId
WHERE CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate
    AND s.Status = 'Active'
ORDER BY o.DiscountPercent DESC;
GO
