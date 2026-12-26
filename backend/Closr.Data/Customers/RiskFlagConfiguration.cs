using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Customers;

public class RiskFlagConfiguration : IEntityTypeConfiguration<RiskFlag>
{
    public void Configure(EntityTypeBuilder<RiskFlag> builder)
    {
        builder.ToTable("risk_flags", "customers");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(f => f.CustomerId).HasColumnName("customer_id");
        builder.Property(f => f.Reason).HasColumnName("reason").HasMaxLength(300);
        builder.Property(f => f.OrderNumber).HasColumnName("order_number");
        builder.Property(f => f.CreatedAt).HasColumnName("created_at");

        builder.HasData(CustomersSeed.RiskFlags);
    }
}