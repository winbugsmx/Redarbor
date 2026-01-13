using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Products
{
    public sealed class Product
    {
        public Guid Id { get; private set; }
        public Guid CategoryId { get; private set; }
        public string Name { get; private set; }
        public string Sku { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAtUtc { get; private set; }
        public DateTime? UpdatedAtUtc { get; private set; }

        private Product()
        {
        }

        public Product(Guid id, Guid categoryId, string name, string sku, string description, decimal price, bool isActive, DateTime createdAtUtc, DateTime? updatedAtUtc)
        {
            Id = id;
            CategoryId = categoryId;
            Name = name;
            Sku = sku;
            Description = description;
            Price = price;
            IsActive = isActive;
            CreatedAtUtc = createdAtUtc;
            UpdatedAtUtc = updatedAtUtc;
        }
    }
}
