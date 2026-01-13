using Inventory.Domain.Inventory;

namespace Inventory.Infrastructure.Repositories.Read
{
    public interface IInventoryMovementReadRepository
    {
        Task<InventoryMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<InventoryMovement>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<InventoryMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
        Task<IEnumerable<InventoryMovement>> GetByProductIdAndDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
        Task<int> GetCurrentStockByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}





