using FullStack0507.MyDomain.Entities.ProductContext;
using FullStack0507.MyDomain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FullStack0507.MyInfrastructure.Persistence.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        //IX_Table_FEILDS

        builder.ToTable(nameof(Product));

        builder.Property(template => template.Name)
             .IsRequired()
             .HasMaxLength(300);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnName("Price")
            .HasPrecision(18, 2);

        //price.Property(p => p.Currency)
        //            .HasColumnName("PriceCurrency")
        //            .HasMaxLength(3)
        //            .IsRequired();
    }
}
