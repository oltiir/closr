using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Customers;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers", "customers");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(200);
        builder.Property(c => c.Phone).HasColumnName("phone").HasMaxLength(50);
        builder.Property(c => c.Email).HasColumnName("email").HasMaxLength(200);
        builder.Property(c => c.MergedIntoId).HasColumnName("merged_into_id");

        builder.HasOne<Customer>().WithMany()
            .HasForeignKey(c => c.MergedIntoId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(c => c.Identities).WithOne().HasForeignKey(i => i.CustomerId);
        builder.HasMany(c => c.RiskFlags).WithOne().HasForeignKey(f => f.CustomerId);

        builder.HasData(CustomersSeed.Customers);
    }
}