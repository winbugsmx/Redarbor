using System.Collections.Generic;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Categories;

namespace Inventory.Application.Categories.Queries.GetAllCategories
{
    public sealed class GetAllCategoriesQuery : IQuery<IReadOnlyCollection<Category>>
    {
    }
}






