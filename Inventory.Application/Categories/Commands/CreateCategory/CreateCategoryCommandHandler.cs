using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Categories;

namespace Inventory.Application.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand, CreateCategoryResult>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IDateTimeProvider dateTimeProvider)
        {
            _categoryRepository = categoryRepository;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<CreateCategoryResult> HandleAsync(CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            var exists = await _categoryRepository.ExistsByNameAsync(command.Name, cancellationToken);
            if (exists)
            {
                throw new InvalidOperationException("Category name already exists.");
            }
            var category = new Category(Guid.NewGuid(), command.Name, command.Description, true, _dateTimeProvider.UtcNow, null);
            await _categoryRepository.AddAsync(category, cancellationToken);
            return new CreateCategoryResult(category.Id);
        }
    }
}






