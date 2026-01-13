using System;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Application.Common.Services;
using Inventory.Domain.Products;

namespace Inventory.Application.Products.Commands.CreateProduct
{
    public sealed class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        public CreateProductCommandHandler(IProductRepository productRepository, ICategoryRepository categoryRepository, IDateTimeProvider dateTimeProvider)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<CreateProductResult> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var categoryExists = await _categoryRepository.ExistsAsync(command.CategoryId, cancellationToken);
            if (!categoryExists)
            {
                throw new InvalidOperationException("Category does not exist.");
            }
            var skuExists = await _productRepository.ExistsBySkuAsync(command.Sku, cancellationToken);
            if (skuExists)
            {
                throw new InvalidOperationException("Product SKU already exists.");
            }
            var product = new Product(Guid.NewGuid(), command.CategoryId, command.Name, command.Sku, command.Description, command.Price, true, _dateTimeProvider.UtcNow, null);
            await _productRepository.AddAsync(product, cancellationToken);
            return new CreateProductResult(product.Id);
        }
    }
}






