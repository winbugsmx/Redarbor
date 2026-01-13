using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Stocks;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Repositories
{
    public class ProductStockRepositoryTests
    {
        [Fact]
        public async Task GetByProductIdAsync_ShouldReturnStock_WhenExists()
        {
            var productId = Guid.NewGuid();
            var stock = new ProductStock(productId, 10, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            mockReadRepository.Setup(x => x.GetByProductIdAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(stock);
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetByProductIdAsync(productId, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(productId, result.ProductId);
            Assert.Equal(10, result.CurrentQuantity);
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllStocks()
        {
            var stocks = new List<ProductStock>
            {
                new ProductStock(Guid.NewGuid(), 10, DateTime.UtcNow, DateTime.UtcNow),
                new ProductStock(Guid.NewGuid(), 20, DateTime.UtcNow, DateTime.UtcNow),
                new ProductStock(Guid.NewGuid(), 30, DateTime.UtcNow, DateTime.UtcNow)
            };
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            mockReadRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(stocks);
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetAllAsync(CancellationToken.None);
            Assert.Equal(3, result.Count);
        }
        [Fact]
        public async Task AddAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var stock = new ProductStock(productId, 10, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.AddAsync(stock, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateOrUpdateAsync(stock, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task UpdateAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var stock = new ProductStock(productId, 20, DateTime.UtcNow, DateTime.UtcNow);
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.UpdateAsync(stock, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateOrUpdateAsync(stock, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task DeleteAsync_ShouldCallWriteRepository()
        {
            var productId = Guid.NewGuid();
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.DeleteAsync(productId, CancellationToken.None);
            mockWriteRepository.Verify(x => x.DeleteAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task ExistsAsync_ShouldReturnTrue_WhenStockExists()
        {
            var productId = Guid.NewGuid();
            var mockReadRepository = new Mock<IProductStockReadRepository>();
            var mockWriteRepository = new Mock<IProductStockWriteRepository>();
            mockReadRepository.Setup(x => x.ExistsAsync(productId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            var repository = new ProductStockRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.ExistsAsync(productId, CancellationToken.None);
            Assert.True(result);
        }
    }
}
