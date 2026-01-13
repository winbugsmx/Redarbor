using System;

namespace Inventory.Application.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryResult
    {
        public Guid Id { get; }
        public CreateCategoryResult(Guid id)
        {
            Id = id;
        }
    }
}






