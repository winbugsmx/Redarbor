using System;

namespace Inventory.Application.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryResult
    {
        public Guid Id { get; }
        public UpdateCategoryResult(Guid id)
        {
            Id = id;
        }
    }
}






