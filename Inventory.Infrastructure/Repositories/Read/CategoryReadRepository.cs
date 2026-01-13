using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Categories;
using Inventory.Infrastructure.Persistence;

namespace Inventory.Infrastructure.Repositories.Read
{
    public class CategoryReadRepository : ICategoryReadRepository
    {
        private readonly InventoryDbContext _context;
        public CategoryReadRepository(InventoryDbContext context)
        {
            _context = context;
        }
        public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
        public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories.ToListAsync(cancellationToken);
        }
        public async Task<IEnumerable<Category>> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories.Where(c => c.IsActive).ToListAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Categories.AnyAsync(c => c.Id == id, cancellationToken);
        }
    }
}





