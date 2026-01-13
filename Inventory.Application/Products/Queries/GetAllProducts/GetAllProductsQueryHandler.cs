using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Queries.GetAllProducts
{
    public sealed class GetAllProductsQueryHandler : IQueryHandler<GetAllProductsQuery, IReadOnlyCollection<Product>>
    {
        private readonly IProductRepository _productRepository;
        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public Task<IReadOnlyCollection<Product>> HandleAsync(GetAllProductsQuery query, CancellationToken cancellationToken)
        {
            return _productRepository.GetAllAsync(cancellationToken);
        }
    }
}






