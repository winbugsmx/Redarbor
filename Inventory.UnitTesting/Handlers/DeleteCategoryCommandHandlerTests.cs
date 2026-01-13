using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Commands.DeleteCategory;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class DeleteCategoryCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldDeleteCategory_WhenCategoryExists()
        {
            var categoryId = Guid.NewGuid();
            var category = new Category(categoryId, "Test Category", "Description", true, DateTime.UtcNow, null);
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(category);
            var handler = new DeleteCategoryCommandHandler(mockRepository.Object);
            var command = new DeleteCategoryCommand(categoryId);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(categoryId, result.Id);
            mockRepository.Verify(x => x.DeleteAsync(categoryId, It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenCategoryNotFound()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);
            var handler = new DeleteCategoryCommandHandler(mockRepository.Object);
            var command = new DeleteCategoryCommand(Guid.NewGuid());
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}
