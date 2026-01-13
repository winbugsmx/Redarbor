using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Inventory;
using Inventory.Domain.Stocks;

namespace Inventory.Application.InventoryMovements.Commands.RegisterInventoryMovement
{
    public sealed class RegisterInventoryMovementCommandHandler : ICommandHandler<RegisterInventoryMovementCommand, RegisterInventoryMovementResult>
    {
        private readonly IProductRepository _productRepository;
        private readonly IInventoryMovementRepository _movementRepository;
        private readonly IProductStockRepository _stockRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        public RegisterInventoryMovementCommandHandler(IProductRepository productRepository, IInventoryMovementRepository movementRepository, IProductStockRepository stockRepository, IDateTimeProvider dateTimeProvider)
        {
            _productRepository = productRepository;
            _movementRepository = movementRepository;
            _stockRepository = stockRepository;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<RegisterInventoryMovementResult> HandleAsync(RegisterInventoryMovementCommand command, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(command.ProductId, cancellationToken);
            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }
            if (command.Quantity <= 0)
            {
                throw new InvalidOperationException("Quantity must be greater than zero.");
            }
            var movementId = Guid.NewGuid();
            var movement = new InventoryMovement(movementId, command.ProductId, command.MovementType, command.Quantity, command.UnitCost, command.MovementDateUtc, _dateTimeProvider.UtcNow);
            await _movementRepository.AddAsync(movement, cancellationToken);
            var quantityChange = command.MovementType == InventoryMovementType.Entry ? command.Quantity : -command.Quantity;
            var existingStock = await _stockRepository.GetByProductIdAsync(command.ProductId, cancellationToken);
            if (existingStock == null)
            {
                var newStock = new ProductStock(command.ProductId, quantityChange, command.MovementDateUtc, _dateTimeProvider.UtcNow);
                await _stockRepository.AddAsync(newStock, cancellationToken);
            }
            else
            {
                var newQuantity = existingStock.CurrentQuantity + quantityChange;
                var updatedStock = new ProductStock(existingStock.ProductId, newQuantity, command.MovementDateUtc, _dateTimeProvider.UtcNow);
                await _stockRepository.UpdateAsync(updatedStock, cancellationToken);
            }
            return new RegisterInventoryMovementResult(movement.Id);
        }
    }
}






