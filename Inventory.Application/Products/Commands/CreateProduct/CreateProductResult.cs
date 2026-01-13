using System;

namespace Inventory.Application.Products.Commands.CreateProduct
{
    public sealed class CreateProductResult
    {
        public Guid Id { get; }
        public CreateProductResult(Guid id)
        {
            Id = id;
        }
    }
}






