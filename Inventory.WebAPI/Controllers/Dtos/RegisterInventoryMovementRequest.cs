using System;
using Inventory.Domain.Inventory;

namespace Inventory.WebAPI.Controllers.Dtos
{
    public sealed class RegisterInventoryMovementRequest
    {
        public Guid ProductId { get; set; }
        public InventoryMovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public decimal? UnitCost { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime MovementDateUtc { get; set; }
    }
}


