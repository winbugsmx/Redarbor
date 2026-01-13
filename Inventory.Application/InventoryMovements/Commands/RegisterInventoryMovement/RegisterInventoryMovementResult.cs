using System;

namespace Inventory.Application.InventoryMovements.Commands.RegisterInventoryMovement
{
    public sealed class RegisterInventoryMovementResult
    {
        public Guid Id { get; }
        public RegisterInventoryMovementResult(Guid id)
        {
            Id = id;
        }
    }
}






