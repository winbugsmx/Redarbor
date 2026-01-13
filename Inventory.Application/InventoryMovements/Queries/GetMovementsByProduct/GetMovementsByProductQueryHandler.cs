using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Inventory.Application.Common.Abstractions;
using Inventory.Application.Common.Abstractions.Repositories;
using Inventory.Domain.Inventory;

namespace Inventory.Application.InventoryMovements.Queries.GetMovementsByProduct
{
    public sealed class GetMovementsByProductQueryHandler : IQueryHandler<GetMovementsByProductQuery, IReadOnlyCollection<InventoryMovement>>
    {
        private readonly IInventoryMovementRepository _movementRepository;
        public GetMovementsByProductQueryHandler(IInventoryMovementRepository movementRepository)
        {
            _movementRepository = movementRepository;
        }
        public Task<IReadOnlyCollection<InventoryMovement>> HandleAsync(GetMovementsByProductQuery query, CancellationToken cancellationToken)
        {
            return _movementRepository.GetByProductIdAsync(query.ProductId, cancellationToken);
        }
    }
}






