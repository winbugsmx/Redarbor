using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Products.Commands.DeleteProduct;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class DeleteProductCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldDeleteProduct_WhenProductExists()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var handler = new DeleteProductCommandHandler(mockRepository.Object);
            var command = new DeleteProductCommand(productId);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            mockRepository.Verify(x => x.DeleteAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenProductNotFound()
        {
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product?)null);
            var handler = new DeleteProductCommandHandler(mockRepository.Object);
            var command = new DeleteProductCommand(Guid.NewGuid());
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}
