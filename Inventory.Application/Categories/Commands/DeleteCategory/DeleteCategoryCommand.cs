using System;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryCommand : ICommand<DeleteCategoryResult>
    {
        public Guid Id { get; }
        public DeleteCategoryCommand(Guid id)
        {
            Id = id;
        }
    }
}






