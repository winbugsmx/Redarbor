using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Queries.GetAllCategories;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class GetAllCategoriesQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnAllCategories()
        {
            var categories = new List<Category>
            {
                new Category(Guid.NewGuid(), "Category 1", "Description 1", true, DateTime.UtcNow, null),
                new Category(Guid.NewGuid(), "Category 2", "Description 2", true, DateTime.UtcNow, null),
                new Category(Guid.NewGuid(), "Category 3", "Description 3", false, DateTime.UtcNow, null)
            };
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(categories);
            var handler = new GetAllCategoriesQueryHandler(mockRepository.Object);
            var query = new GetAllCategoriesQuery();
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(3, result.Count);
            mockRepository.Verify(x => x.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldReturnEmptyList_WhenNoCategories()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Category>());
            var handler = new GetAllCategoriesQueryHandler(mockRepository.Object);
            var query = new GetAllCategoriesQuery();
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Empty(result);
        }
    }
}
