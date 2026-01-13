using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Products;

namespace Inventory.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("Id").IsRequired();
            builder.Property(p => p.CategoryId).HasColumnName("CategoryId").IsRequired();
            builder.Property(p => p.Name).HasColumnName("Name").HasMaxLength(200).IsRequired();
            builder.Property(p => p.Sku).HasColumnName("Sku").HasMaxLength(100).IsRequired();
            builder.Property(p => p.Description).HasColumnName("Description").HasMaxLength(1000);
            builder.Property(p => p.Price).HasColumnName("Price").HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(p => p.IsActive).HasColumnName("IsActive").IsRequired();
            builder.Property(p => p.CreatedAtUtc).HasColumnName("CreatedAtUtc").IsRequired();
            builder.Property(p => p.UpdatedAtUtc).HasColumnName("UpdatedAtUtc");
            builder.HasIndex(p => p.Sku).IsUnique();
            builder.HasIndex(p => p.CategoryId);
        }
    }
}





