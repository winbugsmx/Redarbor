using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Domain.Products;

namespace Inventory.Application.Common.Abstractions.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Product>> GetActiveAsync(CancellationToken cancellationToken);
        Task<IReadOnlyCollection<Product>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken);
        Task AddAsync(Product product, CancellationToken cancellationToken);
        Task UpdateAsync(Product product, CancellationToken cancellationToken);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}






