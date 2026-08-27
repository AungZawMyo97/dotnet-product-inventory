using Dapper;
using ProductInventory.Models;

namespace ProductInventory.Data;

public sealed class ProductRepository(ISqlConnectionFactory connectionFactory) : IProductRepository
{
    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        const string sql = """
            SELECT Id, Name, Price, CreatedAtUtc, UpdatedAtUtc
            FROM dbo.Products
            ORDER BY Name;
            """;

        using var connection = _connectionFactory.CreateConnection();
        var products = await connection.QueryAsync<Product>(sql);

        return products.AsList();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT Id, Name, Price, CreatedAtUtc, UpdatedAtUtc
            FROM dbo.Products
            WHERE Id = @Id;
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = """
            INSERT INTO dbo.Products (Name, Price)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Price);
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, product);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = """
            UPDATE dbo.Products
            SET Name = @Name,
                Price = @Price,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE Id = @Id;
            """;

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, product);

        return affectedRows == 1;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Products WHERE Id = @Id;";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });

        return affectedRows == 1;
    }
}
