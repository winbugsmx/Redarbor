using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.InventoryMovements.Commands.RegisterInventoryMovement;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Inventory.Domain.Inventory;
using Inventory.Domain.Stocks;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class RegisterInventoryMovementCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldRegisterEntryMovement_WhenValidCommand()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            mockStockRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ProductStock?)null);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(productId, InventoryMovementType.Entry, 10, 50m, fixedDate);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            mockMovementRepository.Verify(x => x.AddAsync(It.IsAny<InventoryMovement>(), It.IsAny<CancellationToken>()), Times.Once);
            mockStockRepository.Verify(x => x.AddAsync(It.Is<ProductStock>(s => s.CurrentQuantity == 10), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldRegisterExitMovement_WhenValidCommand()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var existingStock = new ProductStock(productId, 20, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1));
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            mockStockRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingStock);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(productId, InventoryMovementType.Exit, 5, null, fixedDate);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            mockStockRepository.Verify(x => x.UpdateAsync(It.Is<ProductStock>(s => s.CurrentQuantity == 15), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldUpdateExistingStock_WhenStockExists()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var existingStock = new ProductStock(productId, 10, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1));
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            mockStockRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingStock);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(productId, InventoryMovementType.Entry, 5, 50m, fixedDate);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            mockStockRepository.Verify(x => x.UpdateAsync(It.Is<ProductStock>(s => s.CurrentQuantity == 15), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenProductNotFound()
        {
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockProductRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product?)null);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(Guid.NewGuid(), InventoryMovementType.Entry, 10, 50m, DateTime.UtcNow);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenQuantityIsZero()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(productId, InventoryMovementType.Entry, 0, 50m, DateTime.UtcNow);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenQuantityIsNegative()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockProductRepository = new Mock<IProductRepository>();
            var mockMovementRepository = new Mock<IInventoryMovementRepository>();
            var mockStockRepository = new Mock<IProductStockRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var handler = new RegisterInventoryMovementCommandHandler(mockProductRepository.Object, mockMovementRepository.Object, mockStockRepository.Object, mockDateTimeProvider.Object);
            var command = new RegisterInventoryMovementCommand(productId, InventoryMovementType.Entry, -5, 50m, DateTime.UtcNow);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}
