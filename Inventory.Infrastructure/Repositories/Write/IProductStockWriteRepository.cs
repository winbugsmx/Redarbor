using Inventory.Domain.Stocks;

namespace Inventory.Infrastructure.Repositories.Write
{
    public interface IProductStockWriteRepository
    {
        Task CreateOrUpdateAsync(ProductStock stock, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid productId, CancellationToken cancellationToken = default);
    }
}





