using CleanStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanStore.Infrastructure.Data.Mappings
{
    public class ProductMap : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product");

            builder.HasKey(p => p.Id);
            builder
                .Property(p => p.Title)
                .HasColumnName("Title")
                .HasColumnType("NVARCHAR")
                .HasMaxLength(200)
                .IsRequired();
        }
    }
}
