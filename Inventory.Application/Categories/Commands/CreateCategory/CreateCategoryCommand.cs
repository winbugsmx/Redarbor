using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommand : ICommand<CreateCategoryResult>
    {
        public string Name { get; }
        public string Description { get; }
        public CreateCategoryCommand(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}






