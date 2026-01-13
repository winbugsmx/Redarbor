using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Products.Queries.GetAllProducts;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class GetAllProductsQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnAllProducts()
        {
            var categoryId = Guid.NewGuid();
            var products = new List<Product>
            {
                new Product(Guid.NewGuid(), categoryId, "Product 1", "SKU001", "Description 1", 100m, true, DateTime.UtcNow, null),
                new Product(Guid.NewGuid(), categoryId, "Product 2", "SKU002", "Description 2", 200m, true, DateTime.UtcNow, null),
                new Product(Guid.NewGuid(), categoryId, "Product 3", "SKU003", "Description 3", 300m, false, DateTime.UtcNow, null)
            };
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(products);
            var handler = new GetAllProductsQueryHandler(mockRepository.Object);
            var query = new GetAllProductsQuery();
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            mockRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldReturnEmptyList_WhenNoProducts()
        {
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Product>());
            var handler = new GetAllProductsQueryHandler(mockRepository.Object);
            var query = new GetAllProductsQuery();
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
