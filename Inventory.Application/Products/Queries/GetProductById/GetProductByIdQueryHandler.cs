using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Queries.GetProductById
{
    public sealed class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, Product?>
    {
        private readonly IProductRepository _productRepository;
        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public Task<Product?> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            return _productRepository.GetByIdAsync(query.Id, cancellationToken);
        }
    }
}






