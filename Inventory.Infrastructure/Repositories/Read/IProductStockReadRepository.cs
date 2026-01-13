using Inventory.Domain.Stocks;

namespace Inventory.Infrastructure.Repositories.Read
{
    public interface IProductStockReadRepository
    {
        Task<ProductStock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ProductStock>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}





