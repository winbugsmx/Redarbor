using System.Collections.Generic;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Queries.GetAllProducts
{
    public sealed class GetAllProductsQuery : IQuery<IReadOnlyCollection<Product>>
    {
    }
}






