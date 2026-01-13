using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;

namespace Inventory.Application.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand, DeleteCategoryResult>
    {
        private readonly ICategoryRepository _categoryRepository;
        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<DeleteCategoryResult> HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(command.Id, cancellationToken);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found.");
            }
            await _categoryRepository.DeleteAsync(command.Id, cancellationToken);
            return new DeleteCategoryResult(command.Id);
        }
    }
}






