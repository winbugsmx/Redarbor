using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Commands.UpdateProduct
{
    public sealed class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, UpdateProductResult>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        public UpdateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository, IDateTimeProvider dateTimeProvider)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<UpdateProductResult> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(command.Id, cancellationToken);
            if (product == null)
            {
                throw new InvalidOperationException("Product not found.");
            }
            var categoryExists = await _categoryRepository.ExistsAsync(command.CategoryId, cancellationToken);
            if (!categoryExists)
            {
                throw new InvalidOperationException("Category does not exist.");
            }
            var updatedProduct = new Product(product.Id, command.CategoryId, command.Name, command.Sku, command.Description, command.Price, command.IsActive, product.CreatedAtUtc, _dateTimeProvider.UtcNow);
            await _productRepository.UpdateAsync(updatedProduct, cancellationToken);
            return new UpdateProductResult(updatedProduct.Id);
        }
    }
}






