using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Domain.Stocks;

namespace Inventory.Application.Common.Abstractions.Repositories
{
    public interface IProductStockRepository
    {
        Task<ProductStock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<ProductStock>> GetAllAsync(CancellationToken cancellationToken);
        Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken);
        Task AddAsync(ProductStock stock, CancellationToken cancellationToken);
        Task UpdateAsync(ProductStock stock, CancellationToken cancellationToken);
        Task DeleteAsync(Guid productId, CancellationToken cancellationToken);
    }
}






