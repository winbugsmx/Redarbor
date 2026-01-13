using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;

namespace Inventory.Application.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommandHandler : ICommandHandler<UpdateCategoryCommand, UpdateCategoryResult>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IDateTimeProvider dateTimeProvider)
        {
            _categoryRepository = categoryRepository;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<UpdateCategoryResult> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, cancellationToken);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found.");
            }
            var updatedCategory = new Domain.Categories.Category(category.Id, command.Name, command.Description, command.IsActive, category.CreatedAtUtc, _dateTimeProvider.UtcNow);
            await _categoryRepository.UpdateAsync(updatedCategory, cancellationToken);
            return new UpdateCategoryResult(updatedCategory.Id);
        }
    }
}






