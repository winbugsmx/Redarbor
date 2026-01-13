using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Products;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Read
{
    public class ProductReadRepository : IProductReadRepository
    {
        private readonly InventoryDbContext _context;
        public ProductReadRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }
        public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken);
        }
        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products.ToListAsync(cancellationToken);
        }
        public async Task<IEnumerable<Product>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products.Where(p => p.IsActive).ToListAsync(cancellationToken);
        }
        public async Task<IEnumerable<Product>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Products.Where(p => p.CategoryId == categoryId).ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Products.AnyAsync(p => p.Id == id, cancellationToken);
        }
        public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default)
        {
            return await _context.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
        }
    }
}





