using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.InventoryMovements.Queries.GetMovementsByProduct;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Inventory;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class GetMovementsByProductQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnMovements_WhenExists()
        {
            var productId = Guid.NewGuid();
            var movements = new List<InventoryMovement>
            {
                new InventoryMovement(Guid.NewGuid(), productId, InventoryMovementType.Entry, 10, 50m, DateTime.UtcNow.AddDays(-2), DateTime.UtcNow.AddDays(-2)),
                new InventoryMovement(Guid.NewGuid(), productId, InventoryMovementType.Exit, 5, null, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(-1)),
                new InventoryMovement(Guid.NewGuid(), productId, InventoryMovementType.Entry, 20, 60m, DateTime.UtcNow, DateTime.UtcNow)
            };
            var mockRepository = new Mock<IInventoryMovementRepository>();
            mockRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(movements);
            var handler = new GetMovementsByProductQueryHandler(mockRepository.Object);
            var query = new GetMovementsByProductQuery(productId);
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            mockRepository.Verify(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldReturnEmptyList_WhenNoMovements()
        {
            var productId = Guid.NewGuid();
            var mockRepository = new Mock<IInventoryMovementRepository>();
            mockRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<InventoryMovement>());
            var handler = new GetMovementsByProductQueryHandler(mockRepository.Object);
            var query = new GetMovementsByProductQuery(productId);
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
