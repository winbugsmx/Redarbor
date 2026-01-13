using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;

namespace Inventory.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ICategoryReadRepository _readRepository;
        private readonly ICategoryWriteRepository _writeRepository;
        public CategoryRepository(ICategoryReadRepository readRepository, ICategoryWriteRepository writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }
        public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _readRepository.GetByIdAsync(id, cancellationToken);
        }
        public async Task<IReadOnlyCollection<Category>> GetAllAsync(CancellationToken cancellationToken)
        {
            var categories = await _readRepository.GetAllAsync(cancellationToken);
            return categories.ToList().AsReadOnly();
        }
        public async Task<IReadOnlyCollection<Category>> GetActiveAsync(CancellationToken cancellationToken)
        {
            var categories = await _readRepository.GetActiveAsync(cancellationToken);
            return categories.ToList().AsReadOnly();
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _readRepository.ExistsAsync(id, cancellationToken);
        }
        public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        {
            var categories = await _readRepository.GetAllAsync(cancellationToken);
            return categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        public async Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            await _writeRepository.CreateAsync(category, cancellationToken);
        }
        public async Task UpdateAsync(Category category, CancellationToken cancellationToken)
        {
            await _writeRepository.UpdateAsync(category, cancellationToken);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            await _writeRepository.DeleteAsync(id, cancellationToken);
        }
    }
}





