using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Stocks;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Read
{
    public class ProductStockReadRepository : IProductStockReadRepository
    {
        private readonly InventoryDbContext _context;
        public ProductStockReadRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<ProductStock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.ProductStocks.FirstOrDefaultAsync(ps => ps.ProductId == productId, cancellationToken);
        }
        public async Task<IEnumerable<ProductStock>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.ProductStocks.ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken = default)
        {
            return await _context.ProductStocks.AnyAsync(ps => ps.ProductId == productId, cancellationToken);
        }
    }
}





