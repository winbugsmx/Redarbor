using System;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Categories;

namespace Inventory.Application.Categories.Queries.GetCategoryById
{
    public sealed class GetCategoryByIdQuery : IQuery<Category?>
    {
        public Guid Id { get; }
        public GetCategoryByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}






