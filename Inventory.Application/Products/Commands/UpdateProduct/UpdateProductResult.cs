using System;

namespace Inventory.Application.Products.Commands.UpdateProduct
{
    public sealed class UpdateProductResult
    {
        public Guid Id { get; }
        public UpdateProductResult(Guid id)
        {
            Id = id;
        }
    }
}






