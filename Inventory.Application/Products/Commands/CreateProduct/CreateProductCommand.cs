using System;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommand : ICommand<CreateProductResult>
    {
        public Guid CategoryId { get; }
        public string Name { get; }
        public string Sku { get; }
        public string Description { get; }
        public decimal Price { get; }
        public CreateProductCommand(Guid categoryId, string name, string sku, string description, decimal price)
        {
            CategoryId = categoryId;
            Name = name;
            Sku = sku;
            Description = description;
            Price = price;
        }
    }
}






