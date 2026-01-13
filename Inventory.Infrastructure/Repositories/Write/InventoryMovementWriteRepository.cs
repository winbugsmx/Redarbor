using Dapper;
using Inventory.Domain.Inventory;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Write
{
    public class InventoryMovementWriteRepository : IInventoryMovementWriteRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public InventoryMovementWriteRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public async Task<Guid> CreateAsync(InventoryMovement movement, CancellationToken cancellationToken = default)
        {
            const string sql = @"INSERT INTO InventoryMovements (Id, ProductId, MovementType, Quantity, UnitCost, MovementDateUtc, CreatedAtUtc) 
                                VALUES (@Id, @ProductId, @MovementType, @Quantity, @UnitCost, @MovementDateUtc, @CreatedAtUtc)";
            using var connection = _connectionFactory.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                movement.Id,
                movement.ProductId,
                MovementType = (byte)movement.MovementType,
                movement.Quantity,
                movement.UnitCost,
                movement.MovementDateUtc,
                movement.CreatedAtUtc
            });
            return movement.Id;
        }
        public async Task UpdateProductStockAsync(Guid productId, int quantityChange, DateTime movementDate, CancellationToken cancellationToken = default)
        {
            const string checkSql = "SELECT COUNT(1) FROM ProductStocks WHERE ProductId = @ProductId";
            const string insertSql = @"INSERT INTO ProductStocks (ProductId, CurrentQuantity, LastMovementDateUtc, LastUpdatedAtUtc) 
                                      VALUES (@ProductId, @CurrentQuantity, @LastMovementDateUtc, @LastUpdatedAtUtc)";
            const string updateSql = @"UPDATE ProductStocks 
                                      SET CurrentQuantity = CurrentQuantity + @QuantityChange, 
                                          LastMovementDateUtc = @LastMovementDateUtc, 
                                          LastUpdatedAtUtc = @LastUpdatedAtUtc 
                                      WHERE ProductId = @ProductId";
            using var connection = _connectionFactory.CreateConnection();
            var exists = await connection.ExecuteScalarAsync<int>(checkSql, new { ProductId = productId });
            if (exists == 0)
            {
                await connection.ExecuteAsync(insertSql, new
                {
                    ProductId = productId,
                    CurrentQuantity = quantityChange,
                    LastMovementDateUtc = movementDate,
                    LastUpdatedAtUtc = DateTime.UtcNow
                });
            }
            else
            {
                await connection.ExecuteAsync(updateSql, new
                {
                    ProductId = productId,
                    QuantityChange = quantityChange,
                    LastMovementDateUtc = movementDate,
                    LastUpdatedAtUtc = DateTime.UtcNow
                });
            }
        }
    }
}





