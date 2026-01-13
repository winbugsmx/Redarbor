using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Inventory;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Read
{
    public class InventoryMovementReadRepository : IInventoryMovementReadRepository
    {
        private readonly InventoryDbContext _context;
        public InventoryMovementReadRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<InventoryMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.InventoryMovements.FirstOrDefaultAsync(im => im.Id == id, cancellationToken);
        }
        public async Task<IEnumerable<InventoryMovement>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.InventoryMovements.OrderByDescending(im => im.MovementDateUtc).ToListAsync(cancellationToken);
        }
        public async Task<IEnumerable<InventoryMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.InventoryMovements.Where(im => im.ProductId == productId).OrderByDescending(im => im.MovementDateUtc).ToListAsync(cancellationToken);
        }
        public async Task<IEnumerable<InventoryMovement>> GetByProductIdAndDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
        {
            return await _context.InventoryMovements.Where(im => im.ProductId == productId && im.MovementDateUtc >= startDate && im.MovementDateUtc <= endDate).OrderByDescending(im => im.MovementDateUtc).ToListAsync(cancellationToken);
        }
        public async Task<int> GetCurrentStockByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            var movements = await _context.InventoryMovements.Where(im => im.ProductId == productId).ToListAsync(cancellationToken);
            return movements.Sum(m => m.MovementType == InventoryMovementType.Entry ? m.Quantity : -m.Quantity);
        }
    }
}





