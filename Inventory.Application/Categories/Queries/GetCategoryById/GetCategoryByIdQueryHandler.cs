using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Categories.Queries.GetCategoryById;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;

namespace Inventory.Application.Categories.Queries.GetCategoryById
{
    public sealed class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, Category?>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public Task<Category?> HandleAsync(GetCategoryByIdQuery query, CancellationToken cancellationToken)
        {
            return _categoryRepository.GetByIdAsync(query.Id, cancellationToken);
        }
    }
}






