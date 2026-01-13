using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Commands.UpdateCategory;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class UpdateCategoryCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldUpdateCategory_WhenValidCommand()
        {
            var categoryId = Guid.NewGuid();
            var existingCategory = new Category(categoryId, "Old Name", "Old Description", true, DateTime.UtcNow.AddDays(-1), null);
            var mockRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockRepository.Setup(x => x.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingCategory);
            var handler = new UpdateCategoryCommandHandler(mockRepository.Object, mockDateTimeProvider.Object);
            var command = new UpdateCategoryCommand(categoryId, "New Name", "New Description", true);
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.Equal(categoryId, result.Id);
            mockRepository.Verify(x => x.UpdateAsync(It.Is<Category>(c => c.Name == "New Name" && c.Description == "New Description"), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenCategoryNotFound()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Category?)null);
            var handler = new UpdateCategoryCommandHandler(mockRepository.Object, mockDateTimeProvider.Object);
            var command = new UpdateCategoryCommand(Guid.NewGuid(), "New Name", "New Description", true);
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}
