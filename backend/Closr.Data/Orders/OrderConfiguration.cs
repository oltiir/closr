using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Orders;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders", "orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").ValueGeneratedNever();

        // The demo orders end at 1046, so the first new order is 1047.
        builder.Property(o => o.Number).HasColumnName("number")
            .UseIdentityByDefaultColumn()
            .HasIdentityOptions(startValue: 1047);

        builder.Property(o => o.CustomerId).HasColumnName("customer_id");
        builder.Property(o => o.Address).HasColumnName("address").HasMaxLength(300);
        builder.Property(o => o.Phone).HasColumnName("phone").HasMaxLength(50);
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Total).HasColumnName("total").HasPrecision(10, 2);
        builder.Property(o => o.CreatedAt).HasColumnName("created_at");

        builder.HasIndex(o => o.Number).IsUnique();
        builder.HasIndex(o => o.CustomerId);

        builder.HasMany(o => o.Items).WithOne()
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(OrdersSeed.Orders);
    }
}
