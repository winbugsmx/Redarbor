using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Inventory;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Repositories
{
    public class InventoryMovementRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ShouldReturnMovement_WhenExists()
        {
            var movementId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var movement = new InventoryMovement(movementId, productId, InventoryMovementType.Entry, 10, 50m, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IInventoryMovementReadRepository>();
            var mockWriteRepository = new Mock<IInventoryMovementWriteRepository>();
            mockReadRepository.Setup(x => x.GetByIdAsync(movementId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(movement);
            var repository = new InventoryMovementRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetByIdAsync(movementId, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(movementId, result.Id);
        }
        [Fact]
        public async Task GetByProductIdAsync_ShouldReturnMovements()
        {
            var productId = Guid.NewGuid();
            var movements = new List<InventoryMovement>
            {
                new InventoryMovement(Guid.NewGuid(), productId, InventoryMovementType.Entry, 10, 50m, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1)),
                new InventoryMovement(Guid.NewGuid(), productId, InventoryMovementType.Exit, 5, null, DateTime.UtcNow, DateTime.UtcNow)
            };
            var mockReadRepository = new Mock<IInventoryMovementReadRepository>();
            var mockWriteRepository = new Mock<IInventoryMovementWriteRepository>();
            mockReadRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(movements);
            var repository = new InventoryMovementRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetByProductIdAsync(productId, CancellationToken.None);
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task AddAsync_ShouldCallWriteRepository_ForEntryMovement()
        {
            var movementId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var movement = new InventoryMovement(movementId, productId, InventoryMovementType.Entry, 10, 50m, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IInventoryMovementReadRepository>();
            var mockWriteRepository = new Mock<IInventoryMovementWriteRepository>();
            var repository = new InventoryMovementRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.AddAsync(movement, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateAsync(movement, It.IsAny<CancellationToken>()), Times.Once);
            mockWriteRepository.Verify(x => x.UpdateProductStockAsync(productId, 10, movement.MovementDateUtc, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task AddAsync_ShouldCallWriteRepository_ForExitMovement()
        {
            var movementId = Guid.NewGuid();
            var productId = Guid.NewGuid();
            var movement = new InventoryMovement(movementId, productId, InventoryMovementType.Exit, 5, null, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IInventoryMovementReadRepository>();
            var mockWriteRepository = new Mock<IInventoryMovementWriteRepository>();
            var repository = new InventoryMovementRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.AddAsync(movement, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateAsync(movement, It.IsAny<CancellationToken>()), Times.Once);
            mockWriteRepository.Verify(x => x.UpdateProductStockAsync(productId, -5, movement.MovementDateUtc, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
