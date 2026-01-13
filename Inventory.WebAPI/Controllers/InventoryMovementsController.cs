using Microsoft.AspNetCore.Mvc;
using Inventory.Application.Common.Services;
using Inventory.Application.InventoryMovements.Commands.RegisterInventoryMovement;
using Inventory.Application.InventoryMovements.Queries.GetMovementsByProduct;
using Inventory.WebAPI.Controllers.Dtos;
using System;

namespace Inventory.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class InventoryMovementsController : ControllerBase
    {
        private readonly ICommandExecutor _commandExecutor;
        private readonly IQueryExecutor _queryExecutor;
        public InventoryMovementsController(ICommandExecutor commandExecutor, IQueryExecutor queryExecutor)
        {
            _commandExecutor = commandExecutor;
            _queryExecutor = queryExecutor;
        }
        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterInventoryMovementRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var command = new RegisterInventoryMovementCommand(request.ProductId, request.MovementType, request.Quantity, request.UnitCost, request.MovementDateUtc);
                var result = await _commandExecutor.ExecuteAsync(command, cancellationToken);
                return CreatedAtAction(nameof(GetByProduct), new { productId = request.ProductId }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(Guid productId, CancellationToken cancellationToken)
        {
            var query = new GetMovementsByProductQuery(productId);
            var result = await _queryExecutor.ExecuteAsync(query, cancellationToken);
            return Ok(result);
        }
    }
}

