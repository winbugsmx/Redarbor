using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Queries.GetCategoryById;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class GetCategoryByIdQueryHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldReturnCategory_WhenExists()
        {
            var categoryId = Guid.NewGuid();
            var category = new Category(categoryId, "Test Category", "Description", true, DateTime.UtcNow, null);
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            var handler = new GetCategoryByIdQueryHandler(mockRepository.Object);
            var query = new GetCategoryByIdQuery(categoryId);
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(categoryId, result.Id);
            mockRepository.Verify(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldReturnNull_WhenCategoryNotFound()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);
            var handler = new GetCategoryByIdQueryHandler(mockRepository.Object);
            var query = new GetCategoryByIdQuery(Guid.NewGuid());
            var result = await handler.HandleAsync(query, CancellationToken.None);
            Assert.Null(result);
        }
    }
}
