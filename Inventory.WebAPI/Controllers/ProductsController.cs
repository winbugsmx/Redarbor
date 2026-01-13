using Microsoft.AspNetCore.Mvc;
using Inventory.Application.Common.Services;
using Inventory.Application.Products.Commands.CreateProduct;
using Inventory.Application.Products.Commands.UpdateProduct;
using Inventory.Application.Products.Commands.DeleteProduct;
using Inventory.Application.Products.Queries.GetProductById;
using Inventory.Application.Products.Queries.GetAllProducts;
using Inventory.WebAPI.Controllers.Dtos;
using System;

namespace Inventory.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly ICommandExecutor _commandExecutor;
        private readonly IQueryExecutor _queryExecutor;
        public ProductsController(ICommandExecutor commandExecutor, IQueryExecutor queryExecutor)
        {
            _commandExecutor = commandExecutor;
            _queryExecutor = queryExecutor;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateProductCommand(request.CategoryId, request.Name, request.Sku, request.Description, request.Price);
            var result = await _commandExecutor.ExecuteAsync(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(id);
            var result = await _queryExecutor.ExecuteAsync(query, cancellationToken);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var query = new GetAllProductsQuery();
            var result = await _queryExecutor.ExecuteAsync(query, cancellationToken);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var command = new UpdateProductCommand(id, request.CategoryId, request.Name, request.Sku, request.Description, request.Price, request.IsActive);
                await _commandExecutor.ExecuteAsync(command, cancellationToken);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var command = new DeleteProductCommand(id);
                await _commandExecutor.ExecuteAsync(command, cancellationToken);
                return NoContent();
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }
        }
    }
}

