using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Stocks;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductStockRepository : IProductStockRepository
    {
        private readonly IProductStockReadRepository _readRepository;
        private readonly IProductStockWriteRepository _writeRepository;
        public ProductStockRepository(IProductStockReadRepository readRepository, IProductStockWriteRepository writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }
        public async Task<ProductStock?> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
        {
            return await _readRepository.GetByProductIdAsync(productId, cancellationToken);
        }
        public async Task<IReadOnlyCollection<ProductStock>> GetAllAsync(CancellationToken cancellationToken)
        {
            var stocks = await _readRepository.GetAllAsync(cancellationToken);
            return stocks.ToList().AsReadOnly();
        }
        public async Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken)
        {
            return await _readRepository.ExistsAsync(productId, cancellationToken);
        }
        public async Task AddAsync(ProductStock stock, CancellationToken cancellationToken)
        {
            await _writeRepository.CreateOrUpdateAsync(stock, cancellationToken);
        }
        public async Task UpdateAsync(ProductStock stock, CancellationToken cancellationToken)
        {
            await _writeRepository.CreateOrUpdateAsync(stock, cancellationToken);
        }
        public async Task DeleteAsync(Guid productId, CancellationToken cancellationToken)
        {
            await _writeRepository.DeleteAsync(productId, cancellationToken);
        }
    }
}





