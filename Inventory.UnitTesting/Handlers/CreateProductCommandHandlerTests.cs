using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Products.Commands.CreateProduct;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Products;
using Moq;
using Xunit;
using Inventory.Domain.Categories;

namespace Inventory.UnitTesting.Handlers
{
    public class CreateProductCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldCreateProduct_WhenValidCommand()
        {
            var mockProductRepository = new Mock<IProductRepository>();
            var mockCategoryRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var categoryId = Guid.NewGuid();
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockCategoryRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Category(categoryId, "Test Category", "Description", true, fixedDate, null));
            mockProductRepository.Setup(x => x.ExistsBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            var handler = new CreateProductCommandHandler(mockProductRepository.Object, mockCategoryRepository.Object, mockDateTimeProvider.Object);
            var command = new CreateProductCommand(categoryId, "Test Product", "SKU001", "Description", 100.50m);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            mockProductRepository.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenCategoryNotFound()
        {
            var mockProductRepository = new Mock<IProductRepository>();
            var mockCategoryRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockCategoryRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);
            var handler = new CreateProductCommandHandler(mockProductRepository.Object, mockCategoryRepository.Object, mockDateTimeProvider.Object);
            var command = new CreateProductCommand(Guid.NewGuid(), "Test Product", "SKU001", "Description", 100.50m);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}

