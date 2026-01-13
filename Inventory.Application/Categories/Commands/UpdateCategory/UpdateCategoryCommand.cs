using System;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Categories.Commands.UpdateCategory
{
    public sealed class UpdateCategoryCommand : ICommand<UpdateCategoryResult>
    {
        public Guid Id { get; }
        public string Name { get; }
        public string Description { get; }
        public bool IsActive { get; }
        public UpdateCategoryCommand(Guid id, string name, string description, bool isActive)
        {
            Id = id;
            Name = name;
            Description = description;
            IsActive = isActive;
        }
    }
}






