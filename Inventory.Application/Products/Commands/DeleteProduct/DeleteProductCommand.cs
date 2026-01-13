using System;
using Inventory.Application.Common.Abstractions;

namespace Inventory.Application.Products.Commands.DeleteProduct
{
    public sealed class DeleteProductCommand : ICommand<DeleteProductResult>
    {
        public Guid Id { get; }
        public DeleteProductCommand(Guid id)
        {
            Id = id;
        }
    }
}






