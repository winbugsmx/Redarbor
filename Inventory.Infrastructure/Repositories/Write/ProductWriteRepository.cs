using Dapper;
using Inventory.Domain.Products;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Write
{
    public class ProductWriteRepository : IProductWriteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProductWriteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<Guid> CreateAsync(Product product, CancellationToken cancellationToken = default)
        {
            const string sql = @"INSERT INTO Products (Id, CategoryId, Name, Sku, Description, Price, IsActive, CreatedAtUtc, UpdatedAtUtc) 
                                VALUES (@Id, @CategoryId, @Name, @Sku, @Description, @Price, @IsActive, @CreatedAtUtc, @UpdatedAtUtc)";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                product.Id,
                product.CategoryId,
                product.Name,
                product.Sku,
                product.Description,
                product.Price,
                product.IsActive,
                product.CreatedAtUtc,
                product.UpdatedAtUtc
            });
            return product.Id;
        }
        public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
        {
            const string sql = @"UPDATE Products 
                                SET CategoryId = @CategoryId, Name = @Name, Sku = @Sku, Description = @Description, 
                                    Price = @Price, IsActive = @IsActive, UpdatedAtUtc = @UpdatedAtUtc 
                                WHERE Id = @Id";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                product.Id,
                product.CategoryId,
                product.Name,
                product.Sku,
                product.Description,
                product.Price,
                product.IsActive,
                product.UpdatedAtUtc
            });
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            const string sql = "DELETE FROM Products WHERE Id = @Id";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}





