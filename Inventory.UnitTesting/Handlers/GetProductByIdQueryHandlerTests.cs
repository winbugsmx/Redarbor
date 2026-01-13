using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Products.Queries.GetProductById;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class GetProductByIdQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnProduct_WhenExists()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var handler = new GetProductByIdQueryHandler(mockRepository.Object);
            var query = new GetProductByIdQuery(productId);
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
            mockRepository.Verify(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldReturnNull_WhenProductNotFound()
        {
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product?)null);
            var handler = new GetProductByIdQueryHandler(mockRepository.Object);
            var query = new GetProductByIdQuery(Guid.NewGuid());
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.Null(result);
        }
    }
}
