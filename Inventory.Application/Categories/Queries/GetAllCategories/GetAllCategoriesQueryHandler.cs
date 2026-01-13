using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Categories;

namespace Inventory.Application.Categories.Queries.GetAllCategories
{
    public sealed class GetAllCategoriesQueryHandler : IQueryHandler<GetAllCategoriesQuery, IReadOnlyCollection<Category>>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public Task<IReadOnlyCollection<Category>> HandleAsync(GetAllCategoriesQuery query, CancellationToken cancellationToken)
        {
            return _categoryRepository.GetAllAsync(cancellationToken);
        }
    }
}






