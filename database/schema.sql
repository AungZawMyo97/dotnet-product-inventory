IF DB_ID(N'ProductInventoryDb') IS NULL
BEGIN
    CREATE DATABASE ProductInventoryDb;
END
GO

USE ProductInventoryDb;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL,
        Price INT NOT NULL,
        CreatedAtUtc DATETIME2(0) NOT NULL CONSTRAINT DF_Products_CreatedAtUtc DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2(0) NOT NULL CONSTRAINT DF_Products_UpdatedAtUtc DEFAULT SYSUTCDATETIME(),
        CONSTRAINT CK_Products_Name_NotBlank CHECK (LEN(LTRIM(RTRIM(Name))) > 0),
        CONSTRAINT CK_Products_Price_NotNegative CHECK (Price >= 0)
    );
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL
    AND EXISTS (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.Products', N'U')
            AND name = N'Price'
            AND system_type_id <> TYPE_ID(N'int')
    )
BEGIN
    IF OBJECT_ID(N'dbo.CK_Products_Price_Positive', N'C') IS NOT NULL
        ALTER TABLE dbo.Products DROP CONSTRAINT CK_Products_Price_Positive;

    IF OBJECT_ID(N'dbo.CK_Products_Price_Minimum', N'C') IS NOT NULL
        ALTER TABLE dbo.Products DROP CONSTRAINT CK_Products_Price_Minimum;

    IF OBJECT_ID(N'dbo.CK_Products_Price_NotNegative', N'C') IS NOT NULL
        ALTER TABLE dbo.Products DROP CONSTRAINT CK_Products_Price_NotNegative;

    UPDATE dbo.Products SET Price = FLOOR(Price);
    ALTER TABLE dbo.Products ALTER COLUMN Price INT NOT NULL;
    ALTER TABLE dbo.Products ADD CONSTRAINT CK_Products_Price_NotNegative CHECK (Price >= 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Name, Price)
    VALUES
        (N'Countertop Espresso Grinder', 895000),
        (N'Stainless Prep Scale', 145000),
        (N'Insulated Delivery Tote', 218000),
        (N'Barcode Label Roll', 28500);
END
GO
