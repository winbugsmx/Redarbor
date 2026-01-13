using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;

namespace Inventory.Application.Products.Commands.DeleteProduct
{
    public sealed class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, DeleteProductResult>
    {
        private readonly IProductRepository _productRepository;
        public DeleteProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<DeleteProductResult> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(command.Id, cancellationToken);
            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }
            await _productRepository.DeleteAsync(command.Id, cancellationToken);
            return new DeleteProductResult(command.Id);
        }
    }
}






