using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Inventory
{
    public sealed class InventoryMovement
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public InventoryMovementType MovementType { get; private set; }
        public int Quantity { get; private set; }
        public decimal? UnitCost { get; private set; }
        public DateTime MovementDateUtc { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }

        private InventoryMovement()
        {
        }

        public InventoryMovement(Guid id, Guid productId, InventoryMovementType movementType, int quantity, decimal? unitCost, DateTime movementDateUtc, DateTime createdAtUtc)
        {
            Id = id;
            ProductId = productId;
            MovementType = movementType;
            Quantity = quantity;
            UnitCost = unitCost;
            MovementDateUtc = movementDateUtc;
            CreatedAtUtc = createdAtUtc;
        }
    }
}
