using Inventory.Domain.Products;

namespace Inventory.Infrastructure.Repositories.Write
{
    public interface IProductWriteRepository
    {
        Task<Guid> CreateAsync(Product product, CancellationToken cancellationToken = default);
        Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}





