using System;
using Inventory.Application.Common.Abstractions;
using Inventory.Domain.Inventory;

namespace Inventory.Application.InventoryMovements.Commands.RegisterInventoryMovement
{
    public sealed class RegisterInventoryMovementCommand : ICommand<RegisterInventoryMovementResult>
    {
        public Guid ProductId { get; }
        public InventoryMovementType MovementType { get; }
        public int Quantity { get; }
        public decimal? UnitCost { get; }
        public DateTime MovementDateUtc { get; }
        public RegisterInventoryMovementCommand(Guid productId, InventoryMovementType movementType, int quantity, decimal? unitCost, DateTime movementDateUtc)
        {
            ProductId = productId;
            MovementType = movementType;
            Quantity = quantity;
            UnitCost = unitCost;
            MovementDateUtc = movementDateUtc;
        }
    }
}






