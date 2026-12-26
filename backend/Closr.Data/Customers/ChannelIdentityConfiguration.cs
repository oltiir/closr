using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Customers;

public class ChannelIdentityConfiguration : IEntityTypeConfiguration<ChannelIdentity>
{
    public void Configure(EntityTypeBuilder<ChannelIdentity> builder)
    {
        builder.ToTable("channel_identities", "customers");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(i => i.CustomerId).HasColumnName("customer_id");
        builder.Property(i => i.Channel).HasColumnName("channel").HasMaxLength(20);
        builder.Property(i => i.Handle).HasColumnName("handle").HasMaxLength(200);

        
        builder.HasIndex(i => new { i.Channel, i.Handle }).IsUnique();

        builder.HasData(CustomersSeed.Identities);
    }
}
