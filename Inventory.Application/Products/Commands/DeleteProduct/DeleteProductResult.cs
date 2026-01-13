using System;

namespace Inventory.Application.Products.Commands.DeleteProduct
{
    public sealed class DeleteProductResult
    {
        public Guid Id { get; }
        public DeleteProductResult(Guid id)
        {
            Id = id;
        }
    }
}






