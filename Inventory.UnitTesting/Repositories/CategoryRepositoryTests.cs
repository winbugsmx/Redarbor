using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;
using Inventory.Infrastructure.Repositories;
using Inventory.Infrastructure.Repositories.Read;
using Inventory.Infrastructure.Repositories.Write;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Repositories
{
    public class CategoryRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_ShouldReturnCategory_WhenExists()
        {
            var categoryId = Guid.NewGuid();
            var category = new Category(categoryId, "Test Category", "Description", true, DateTime.UtcNow, null);
            var mockReadRepository = new Mock<ICategoryReadRepository>();
            var mockWriteRepository = new Mock<ICategoryWriteRepository>();
            mockReadRepository.Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            var repository = new CategoryRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetByIdAsync(categoryId, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(categoryId, result.Id);
        }
        [Fact]
        public async Task GetAllAsync_ShouldReturnAllCategories()
        {
            var categories = new List<Category>
            {
                new Category(Guid.NewGuid(), "Category 1", "Description 1", true, DateTime.UtcNow, null),
                new Category(Guid.NewGuid(), "Category 2", "Description 2", true, DateTime.UtcNow, null)
            };
            var mockReadRepository = new Mock<ICategoryReadRepository>();
            var mockWriteRepository = new Mock<ICategoryWriteRepository>();
            mockReadRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            var repository = new CategoryRepository(mockReadRepository.Object, mockWriteRepository.Object);
            var result = await repository.GetAllAsync(CancellationToken.None);
            Assert.Equal(2, result.Count);
        }
        [Fact]
        public async Task AddAsync_ShouldCallWriteRepository()
        {
            var category = new Category(Guid.NewGuid(), "Test Category", "Description", true, DateTime.UtcNow, null);
            var mockReadRepository = new Mock<ICategoryReadRepository>();
            var mockWriteRepository = new Mock<ICategoryWriteRepository>();
            var repository = new CategoryRepository(mockReadRepository.Object, mockWriteRepository.Object);
            await repository.AddAsync(category, CancellationToken.None);
            mockWriteRepository.Verify(x => x.CreateAsync(category, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}

