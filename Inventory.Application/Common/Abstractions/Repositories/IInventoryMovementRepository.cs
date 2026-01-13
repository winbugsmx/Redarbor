using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Domain.Inventory;

namespace Inventory.Application.Common.Abstractions.Repositories
{
    public interface IInventoryMovementRepository
    {
        Task<InventoryMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<InventoryMovement>> GetAllAsync(CancellationToken cancellationToken);
        Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAndDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken);
        Task AddAsync(InventoryMovement movement, CancellationToken cancellationToken);
    }
}






