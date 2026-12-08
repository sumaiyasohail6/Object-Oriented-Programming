-- Run this script in SQL Server Management Studio against database POS.
-- The product table shape is based on the supplied screenshot.
IF DB_ID(N'POS') IS NULL CREATE DATABASE POS;
GO
USE POS;
GO

IF OBJECT_ID(N'dbo.product', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.product
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        SalePrice DECIMAL(18,2) NOT NULL,
        PurchasePrice DECIMAL(18,2) NULL,
        Discount DECIMAL(18,2) NOT NULL CONSTRAINT DF_product_Discount DEFAULT (0)
    );
END;
GO

IF OBJECT_ID(N'dbo.customer', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.customer
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(30) NULL,
        Address NVARCHAR(250) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.[Order]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[Order]
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderDate DATETIME2 NOT NULL,
        CustomerId INT NULL,
        GrandTotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_Order_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.customer(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.OrderItem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItem
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        Items DECIMAL(18,2) NOT NULL,
        SalePrice DECIMAL(18,2) NOT NULL,
        Discount DECIMAL(18,2) NOT NULL,
        TotalPrice DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_OrderItem_Order FOREIGN KEY (OrderId) REFERENCES dbo.[Order](Id),
        CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES dbo.product(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.product)
BEGIN
    INSERT INTO dbo.product (Name, SalePrice, PurchasePrice, Discount)
    VALUES
    (N'Mouse', 500, 450, 0),
    (N'Dell Laptop', 12000, 10000, 200),
    (N'Keyboard', 35000, 30000, 2000),
    (N'Bag', 5500, 0, 0);
END;
GO
