CREATE DATABASE CoffeeShopDB;
GO

USE CoffeeShopDB;
GO


CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY(1,1), 
    Name NVARCHAR(255) NOT NULL,
    Detail NVARCHAR(MAX),
    ImageUrl NVARCHAR(MAX),
    Price DECIMAL(18, 2) NOT NULL,
    IsTrendingProduct BIT NOT NULL DEFAULT 0 
);
GO


INSERT INTO Products (Name, Detail, ImageUrl, Price, IsTrendingProduct)
VALUES 
(N'America', N'Cà phê Americano cổ điển, đậm đà.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 25.00, 1),
(N'Vietnam', N'Cà phê sữa đá truyền thống Việt Nam.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 20.00, 1),
(N'United Kingdom', N'Cà phê Latte phong cách Anh Quốc.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 15.00, 0),
(N'India', N'Cà phê hạt đặc sản từ Ấn Độ.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 15.00, 0),
(N'Russian', N'Cà phê đen mạnh mẽ kiểu Nga.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 25.00, 0),
(N'France', N'Cà phê Cafe au Lait thanh tao kiểu Pháp.', N'https://insanelygoodrecipes.com/wp-content/uploads/2020/07/Cup-Of-Creamy-Coffee-1024x536.webp', 35.00, 0);
GO


SELECT * FROM Products;