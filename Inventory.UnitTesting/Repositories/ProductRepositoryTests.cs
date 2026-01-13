using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;
using Inventory.Domain.Categories;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Repositories
{
    public class ProductRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct_WhenExists()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            mockReadRepository.Setup(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetByIdAsync(productId, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(productId, result.Id);
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProducts()
        {
            var categoryId = Guid.NewGuid();
            var products = new List<Product>
            {
                new Product(Guid.NewGuid(), categoryId, "Product 1", "SKU001", "Description 1", 100m, true, DateTime.UtcNow, null),
                new Product(Guid.NewGuid(), categoryId, "Product 2", "SKU002", "Description 2", 200m, true, DateTime.UtcNow, null)
            };
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            mockReadRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(products);
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetAllAsync(CancellationToken.None);
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task AddAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Test Product", "SKU001", "Description", 100m, true, DateTime.UtcNow, null);
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.AddAsync(product, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task UpdateAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(productId, categoryId, "Updated Product", "SKU001", "Updated Description", 150m, true, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.UpdateAsync(product, CancellationToken.None);
            mockWriteRepository.Verify(x => x.UpdateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task DeleteAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.DeleteAsync(productId, CancellationToken.None);
            mockWriteRepository.Verify(x => x.DeleteAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task ExistsBySkuAsync_ShouldReturnTrue_WhenSkuExists()
        {
            var mockReadRepository = new Mock<IProductReadRepository>();
            var mockWriteRepository = new Mock<IProductWriteRepository>();
            mockReadRepository.Setup(x => x.ExistsBySkuAsync("SKU001", It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            var repository = new ProductRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.ExistsBySkuAsync("SKU001", CancellationToken.None);
            Assert.True(result);
        }
    }
}
