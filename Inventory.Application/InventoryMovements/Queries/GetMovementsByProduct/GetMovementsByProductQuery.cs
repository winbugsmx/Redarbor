using System;
using System.Collections.Generic;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Inventory;

namespace Inventory.Application.InventoryMovements.Queries.GetMovementsByProduct
{
    public sealed class GetMovementsByProductQuery : IQuery<IReadOnlyCollection<InventoryMovement>>
    {
        public Guid ProductId { get; }
        public GetMovementsByProductQuery(Guid productId)
        {
            ProductId = productId;
        }
    }
}






