using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory.Domain.Categories;

namespace Inventory.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("Id").IsRequired();
            builder.Property(c => c.Name).HasColumnName("Name").HasMaxLength(200).IsRequired();
            builder.Property(c => c.Description).HasColumnName("Description").HasMaxLength(500);
            builder.Property(c => c.IsActive).HasColumnName("IsActive").IsRequired();
            builder.Property(c => c.CreatedAtUtc).HasColumnName("CreatedAtUtc").IsRequired();
            builder.Property(c => c.UpdatedAtUtc).HasColumnName("UpdatedAtUtc");
            builder.HasIndex(c => c.Name).IsUnique();
        }
    }
}





