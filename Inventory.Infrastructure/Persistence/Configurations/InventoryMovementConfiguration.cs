using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Inventory;

namespace Inventory.Infrastructure.Persistence.Configurations
{
    public class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovement>
    {
        public void Configure(EntityTypeBuilder<InventoryMovement> builder)
        {
            builder.ToTable("InventoryMovements");
            builder.HasKey(im => im.Id);
            builder.Property(im => im.Id).HasColumnName("Id").IsRequired();
            builder.Property(im => im.ProductId).HasColumnName("ProductId").IsRequired();
            builder.Property(im => im.MovementType).HasColumnName("MovementType").IsRequired().HasConversion<byte>();
            builder.Property(im => im.Quantity).HasColumnName("Quantity").IsRequired();
            builder.Property(im => im.UnitCost).HasColumnName("UnitCost").HasColumnType("decimal(18,2)");
            builder.Property(im => im.MovementDateUtc).HasColumnName("MovementDateUtc").IsRequired();
            builder.Property(im => im.CreatedAtUtc).HasColumnName("CreatedAtUtc").IsRequired();
            builder.HasIndex(im => im.ProductId);
            builder.HasIndex(im => new { im.ProductId, im.MovementDateUtc });
        }
    }
}





