using System;

namespace Inventory.Application.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryResult
    {
        public Guid Id { get; }
        public DeleteCategoryResult(Guid id)
        {
            Id = id;
        }
    }
}






