using Inventory.Domain.Categories;

namespace Inventory.Infrastructure.Repositories.Write
{
    public interface ICategoryWriteRepository
    {
        Task<Guid> CreateAsync(Category category, CancellationToken cancellationToken = default);
        Task UpdateAsync(Category category, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}





