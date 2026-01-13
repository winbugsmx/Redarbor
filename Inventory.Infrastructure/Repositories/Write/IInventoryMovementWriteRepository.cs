using Inventory.Domain.Inventory;

namespace Inventory.Infrastructure.Repositories.Write
{
    public interface IInventoryMovementWriteRepository
    {
        Task<Guid> CreateAsync(InventoryMovement movement, CancellationToken cancellationToken = default);
        Task UpdateProductStockAsync(Guid productId, int quantityChange, DateTime movementDate, CancellationToken cancellationToken = default);
    }
}





