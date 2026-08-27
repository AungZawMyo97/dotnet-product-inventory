using Dapper;
using Microsoft.Data.SqlClient;

namespace ProductInventory.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);

        var configuration = services.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' must include a database name.");
        }

        await EnsureDatabaseExistsAsync(builder, databaseName);
        await EnsureSchemaExistsAsync(connectionString);
    }

    private static async Task EnsureDatabaseExistsAsync(SqlConnectionStringBuilder builder, string databaseName)
    {
        builder.InitialCatalog = "master";

        const string sql = """
            IF DB_ID(@DatabaseName) IS NULL
            BEGIN
                DECLARE @CreateDatabaseSql nvarchar(max) = N'CREATE DATABASE ' + QUOTENAME(@DatabaseName);
                EXEC sys.sp_executesql @CreateDatabaseSql;
            END
            """;

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.ExecuteAsync(sql, new { DatabaseName = databaseName });
    }

    private static async Task EnsureSchemaExistsAsync(string connectionString)
    {
        const string sql = """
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
            END;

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
            END;

            IF NOT EXISTS (SELECT 1 FROM dbo.Products)
            BEGIN
                INSERT INTO dbo.Products (Name, Price)
                VALUES
                    (N'Countertop Espresso Grinder', 895000),
                    (N'Stainless Prep Scale', 145000),
                    (N'Insulated Delivery Tote', 218000),
                    (N'Barcode Label Roll', 28500);
            END;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.ExecuteAsync(sql);
    }
}
