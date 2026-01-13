using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IProductReadRepository _readRepository;
        private readonly IProductWriteRepository _writeRepository;
        public ProductRepository(IProductReadRepository readRepository, IProductWriteRepository writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }
        public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _readRepository.GetByIdAsync(id, cancellationToken);
        }
        public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken)
        {
            return await _readRepository.GetBySkuAsync(sku, cancellationToken);
        }
        public async Task<IReadOnlyCollection<Product>> GetAllAsync(CancellationToken cancellationToken)
        {
            var products = await _readRepository.GetAllAsync(cancellationToken);
            return products.ToList().AsReadOnly();
        }
        public async Task<IReadOnlyCollection<Product>> GetActiveAsync(CancellationToken cancellationToken)
        {
            var products = await _readRepository.GetActiveAsync(cancellationToken);
            return products.ToList().AsReadOnly();
        }
        public async Task<IReadOnlyCollection<Product>> GetByCategoryIdAsync(Guid categoryId, CancellationToken cancellationToken)
        {
            var products = await _readRepository.GetByCategoryIdAsync(categoryId, cancellationToken);
            return products.ToList().AsReadOnly();
        }
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _readRepository.ExistsAsync(id, cancellationToken);
        }
        public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken)
        {
            return await _readRepository.ExistsBySkuAsync(sku, cancellationToken);
        }
        public async Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            await _writeRepository.CreateAsync(product, cancellationToken);
        }
        public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
        {
            await _writeRepository.UpdateAsync(product, cancellationToken);
        }
        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            await _writeRepository.DeleteAsync(id, cancellationToken);
        }
    }
}





