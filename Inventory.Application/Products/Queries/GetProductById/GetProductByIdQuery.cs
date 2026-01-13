using System;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Queries.GetProductById
{
    public sealed class GetProductByIdQuery : IQuery<Product?>
    {
        public Guid Id { get; }
        public GetProductByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}






