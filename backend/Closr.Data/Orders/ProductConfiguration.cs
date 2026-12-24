using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Orders;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // The safety net for the stock rule. OrderRepository already keeps the stock at 0 or more.
        builder.ToTable("products", "orders", table =>
            table.HasCheckConstraint("ck_products_stock", "stock >= 0"));

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(p => p.Series).HasColumnName("series").HasMaxLength(200);
        builder.Property(p => p.Volume).HasColumnName("volume");
        builder.Property(p => p.Price).HasColumnName("price").HasPrecision(10, 2);
        builder.Property(p => p.Stock).HasColumnName("stock");
        builder.Property(p => p.PhotoUrl).HasColumnName("photo_url");
        builder.Property(p => p.PostUrl).HasColumnName("post_url");

        builder.HasIndex(p => new { p.Series, p.Volume }).IsUnique();

        builder.HasData(OrdersSeed.Products);
    }
}
