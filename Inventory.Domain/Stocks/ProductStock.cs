using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Stocks
{
    public sealed class ProductStock
    {
        public Guid ProductId { get; private set; }
        public int CurrentQuantity { get; private set; }
        public DateTime? LastMovementDateUtc { get; private set; }
        public DateTime LastUpdatedAtUtc { get; private set; }

        private ProductStock()
        {
        }

        public ProductStock(Guid productId, int currentQuantity, DateTime? lastMovementDateUtc, DateTime lastUpdatedAtUtc)
        {
            ProductId = productId;
            CurrentQuantity = currentQuantity;
            LastMovementDateUtc = lastMovementDateUtc;
            LastUpdatedAtUtc = lastUpdatedAtUtc;
        }
    }
}