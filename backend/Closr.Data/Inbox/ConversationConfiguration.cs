using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Inbox;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations", "inbox");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(c => c.Channel).HasColumnName("channel");
        builder.Property(c => c.Handle).HasColumnName("handle");
        builder.Property(c => c.CustomerId).HasColumnName("customer_id");
        builder.Property(c => c.CustomerName).HasColumnName("customer_name");
        builder.Property(c => c.CustomerIsRisky).HasColumnName("customer_is_risky");
        builder.Property(c => c.Status).HasColumnName("status");
        builder.Property(c => c.HandOffReason).HasColumnName("hand_off_reason");
        builder.Property(c => c.AssistantReplies).HasColumnName("assistant_replies");
        builder.Property(c => c.AgentId).HasColumnName("agent_id");

        // Nje bisede per llogari
        builder.HasIndex(c => new { c.Channel, c.Handle }).IsUnique();

        builder.HasOne<Agent>().WithMany().HasForeignKey(c => c.AgentId);
        builder.HasMany(c => c.Messages).WithOne().HasForeignKey(m => m.ConversationId);
    }
}
