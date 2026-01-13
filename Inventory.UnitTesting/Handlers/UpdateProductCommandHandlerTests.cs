using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Products.Commands.UpdateProduct;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class UpdateProductCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldUpdateProduct_WhenValidCommand()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var existingProduct = new Product(productId, categoryId, "Old Name", "OLD-SKU", "Old Description", 100m, true, DateTime.UtcNow.AddDays(-1), null);
            var mockProductRepository = new Mock<IProductRepository>();
            var mockCategoryRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingProduct);
            mockCategoryRepository.Setup(x => x.ExistsAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            var handler = new UpdateProductCommandHandler(mockProductRepository.Object, mockCategoryRepository.Object, mockDateTimeProvider.Object);
            var command = new UpdateProductCommand(productId, categoryId, "New Name", "NEW-SKU", "New Description", 200m, true);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            mockProductRepository.Verify(x => x.UpdateAsync(It.Is<Product>(p => p.Name == "New Name" && p.Sku == "NEW-SKU"), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenProductNotFound()
        {
            var mockProductRepository = new Mock<IProductRepository>();
            var mockCategoryRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockProductRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product?)null);
            var handler = new UpdateProductCommandHandler(mockProductRepository.Object, mockCategoryRepository.Object, mockDateTimeProvider.Object);
            var command = new UpdateProductCommand(Guid.NewGuid(), Guid.NewGuid(), "New Name", "NEW-SKU", "Description", 200m, true);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenCategoryNotFound()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var existingProduct = new Product(productId, categoryId, "Old Name", "OLD-SKU", "Description", 100m, true, DateTime.UtcNow, null);
            var mockProductRepository = new Mock<IProductRepository>();
            var mockCategoryRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockProductRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingProduct);
            mockCategoryRepository.Setup(x => x.ExistsAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            var handler = new UpdateProductCommandHandler(mockProductRepository.Object, mockCategoryRepository.Object, mockDateTimeProvider.Object);
            var command = new UpdateProductCommand(productId, categoryId, "New Name", "NEW-SKU", "Description", 200m, true);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}
