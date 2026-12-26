using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Customers;

public class MergeSuggestionConfiguration : IEntityTypeConfiguration<MergeSuggestion>
{
    public void Configure(EntityTypeBuilder<MergeSuggestion> builder)
    {
        builder.ToTable("merge_suggestions", "customers");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(s => s.CustomerId).HasColumnName("customer_id");
        builder.Property(s => s.DuplicateId).HasColumnName("duplicate_id");
        builder.Property(s => s.MatchedOn).HasColumnName("matched_on").HasMaxLength(200);
        builder.Property(s => s.Status).HasColumnName("status").HasMaxLength(20);

        builder.HasOne<Customer>().WithMany()
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Customer>().WithMany()
            .HasForeignKey(s => s.DuplicateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}