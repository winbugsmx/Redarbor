IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'InventoryDB')
BEGIN
    CREATE DATABASE InventoryDB;
END
GO

USE InventoryDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        Id uniqueidentifier NOT NULL PRIMARY KEY,
        Name nvarchar(200) NOT NULL,
        Description nvarchar(500) NULL,
        IsActive bit NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL
    );
    
    CREATE UNIQUE INDEX IX_Categories_Name ON Categories(Name);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        Id uniqueidentifier NOT NULL PRIMARY KEY,
        CategoryId uniqueidentifier NOT NULL,
        Name nvarchar(200) NOT NULL,
        Sku nvarchar(100) NOT NULL,
        Description nvarchar(1000) NULL,
        Price decimal(18,2) NOT NULL,
        IsActive bit NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL
    );
    
    CREATE UNIQUE INDEX IX_Products_Sku ON Products(Sku);
    CREATE INDEX IX_Products_CategoryId ON Products(CategoryId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InventoryMovements')
BEGIN
    CREATE TABLE InventoryMovements (
        Id uniqueidentifier NOT NULL PRIMARY KEY,
        ProductId uniqueidentifier NOT NULL,
        MovementType tinyint NOT NULL,
        Quantity int NOT NULL,
        UnitCost decimal(18,2) NULL,
        MovementDateUtc datetime2 NOT NULL,
        Reference nvarchar(200) NULL,
        Notes nvarchar(500) NULL,
        CreatedAtUtc datetime2 NOT NULL
    );
    
    CREATE INDEX IX_InventoryMovements_ProductId ON InventoryMovements(ProductId);
    CREATE INDEX IX_InventoryMovements_ProductId_MovementDateUtc ON InventoryMovements(ProductId, MovementDateUtc);
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductStocks')
BEGIN
    CREATE TABLE ProductStocks (
        ProductId uniqueidentifier NOT NULL PRIMARY KEY,
        CurrentQuantity int NOT NULL,
        LastMovementDateUtc datetime2 NULL,
        LastUpdatedAtUtc datetime2 NOT NULL
    );
END
GO

PRINT 'Database structure created successfully!';
GO





