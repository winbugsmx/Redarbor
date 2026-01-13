using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Commands.CreateCategory;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Categories;
using Moq;
using Xunit;

namespace Inventory.UnitTesting.Handlers
{
    public class CreateCategoryCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_ShouldCreateCategory_WhenValidCommand()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            mockDateTimeProvider.Setup(x => x.UtcNow).Returns(fixedDate);
            mockRepository.Setup(x => x.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            var handler = new CreateCategoryCommandHandler(mockRepository.Object, mockDateTimeProvider.Object);
            var command = new CreateCategoryCommand("Test Category", "Test Description");
            var result = await handler.HandleAsync(command, CancellationToken.None);
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.Id);
            mockRepository.Verify(x => x.AddAsync(It.IsAny<Category>(), It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task HandleAsync_ShouldThrowException_WhenCategoryNameExists()
        {
            var mockRepository = new Mock<ICategoryRepository>();
            var mockDateTimeProvider = new Mock<IDateTimeProvider>();
            mockRepository.Setup(x => x.ExistsByNameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            var handler = new CreateCategoryCommandHandler(mockRepository.Object, mockDateTimeProvider.Object);
            var command = new CreateCategoryCommand("Existing Category", "Test Description");
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command, CancellationToken.None));
        }
    }
}

