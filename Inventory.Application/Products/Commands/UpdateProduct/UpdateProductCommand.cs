using System;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Products.Commands.UpdateProduct
{
    public sealed class UpdateProductCommand : ICommand<UpdateProductResult>
    {
        public Guid Id { get; }
        public Guid CategoryId { get; }
        public string Name { get; }
        public string Sku { get; }
        public string Description { get; }
        public decimal Price { get; }
        public bool IsActive { get; }
        public UpdateProductCommand(Guid id, Guid categoryId, string name, string sku, string description, decimal price, bool isActive)
        {
            Id = id;
            CategoryId = categoryId;
            Name = name;
            Sku = sku;
            Description = description;
            Price = price;
            IsActive = isActive;
        }
    }
}






