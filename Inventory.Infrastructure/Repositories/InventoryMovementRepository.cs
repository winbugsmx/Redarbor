using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Inventory;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;

namespace Inventory.Infrastructure.Repositories
{
    public class InventoryMovementRepository : IInventoryMovementRepository
    {
        private readonly IInventoryMovementReadRepository _readRepository;
        private readonly IInventoryMovementWriteRepository _writeRepository;
        public InventoryMovementRepository(IInventoryMovementReadRepository readRepository, IInventoryMovementWriteRepository writeRepository)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
        }
        public async Task<InventoryMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _readRepository.GetByIdAsync(id, cancellationToken);
        }
        public async Task<IReadOnlyCollection<InventoryMovement>> GetAllAsync(CancellationToken cancellationToken)
        {
            var movements = await _readRepository.GetAllAsync(cancellationToken);
            return movements.ToList().AsReadOnly();
        }
        public async Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken)
        {
            var movements = await _readRepository.GetByProductIdAsync(productId, cancellationToken);
            return movements.ToList().AsReadOnly();
        }
        public async Task<IReadOnlyCollection<InventoryMovement>> GetByProductIdAndDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
        {
            var movements = await _readRepository.GetByProductIdAndDateRangeAsync(productId, startDate, endDate, cancellationToken);
            return movements.ToList().AsReadOnly();
        }
        public async Task AddAsync(InventoryMovement movement, CancellationToken cancellationToken)
        {
            await _writeRepository.CreateAsync(movement, cancellationToken);
            var quantityChange = movement.MovementType == InventoryMovementType.Entry ? movement.Quantity : -movement.Quantity;
            await _writeRepository.UpdateProductStockAsync(movement.ProductId, quantityChange, movement.MovementDateUtc, cancellationToken);
        }
    }
}





