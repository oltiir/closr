using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Inbox;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages", "inbox");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(m => m.ConversationId).HasColumnName("conversation_id");
        builder.Property(m => m.Sender).HasColumnName("sender");
        builder.Property(m => m.Text).HasColumnName("text");
        builder.Property(m => m.SentAt).HasColumnName("sent_at");
    }
}
