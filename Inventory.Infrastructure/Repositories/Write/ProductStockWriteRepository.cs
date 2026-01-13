using Dapper;
using Inventory.Domain.Stocks;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Write
{
    public class ProductStockWriteRepository : IProductStockWriteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProductStockWriteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task CreateOrUpdateAsync(ProductStock stock, CancellationToken cancellationToken = default)
        {
            const string checkSql = "SELECT COUNT(1) FROM ProductStocks WHERE ProductId = @ProductId";
            const string insertSql = @"INSERT INTO ProductStocks (ProductId, CurrentQuantity, LastMovementDateUtc, LastUpdatedAtUtc) 
                                      VALUES (@ProductId, @CurrentQuantity, @LastMovementDateUtc, @LastUpdatedAtUtc)";
            const string updateSql = @"UPDATE ProductStocks 
                                      SET CurrentQuantity = @CurrentQuantity, LastMovementDateUtc = @LastMovementDateUtc, LastUpdatedAtUtc = @LastUpdatedAtUtc 
                                      WHERE ProductId = @ProductId";
            using var connection = _connectionFactory.CreateConnection();
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, new { stock.ProductId });
            if (exists == 0)
            {
                await connection.ExecuteAsync(insertSql, new
                {
                    stock.ProductId,
                    stock.CurrentQuantity,
                    stock.LastMovementDateUtc,
                    stock.LastUpdatedAtUtc
                });
            }
            else
            {
                await connection.ExecuteAsync(updateSql, new
                {
                    stock.ProductId,
                    stock.CurrentQuantity,
                    stock.LastMovementDateUtc,
                    stock.LastUpdatedAtUtc
                });
            }
        }
        public async Task DeleteAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            const string sql = "DELETE FROM ProductStocks WHERE ProductId = @ProductId";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new { ProductId = productId });
        }
    }
}





