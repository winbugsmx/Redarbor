using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Stocks;

namespace Inventory.Infrastructure.Persistence.Configurations
{
    public class ProductStockConfiguration : IEntityTypeConfiguration<ProductStock>
    {
        public void Configure(EntityTypeBuilder<ProductStock> builder)
        {
            builder.ToTable("ProductStocks");
            builder.HasKey(ps => ps.ProductId);
            builder.Property(ps => ps.ProductId).HasColumnName("ProductId").IsRequired();
            builder.Property(ps => ps.CurrentQuantity).HasColumnName("CurrentQuantity").IsRequired();
            builder.Property(ps => ps.LastMovementDateUtc).HasColumnName("LastMovementDateUtc");
            builder.Property(ps => ps.LastUpdatedAtUtc).HasColumnName("LastUpdatedAtUtc").IsRequired();
        }
    }
}





