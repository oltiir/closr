using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Closr.Data.Inbox;

public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("agents", "inbox");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(a => a.Name).HasColumnName("name");
        builder.Property(a => a.Email).HasColumnName("email");
        builder.Property(a => a.PasswordHash).HasColumnName("password_hash");

        builder.HasIndex(a => a.Email).IsUnique();

        // Agjentet per demo, fjalekalimi: closr-demo
        builder.HasData(
            new Agent
            {
                Id = new Guid("e0000000-0000-0000-0000-000000000001"),
                Name = "Era Hoxha",
                Email = "era@kapitulli.test",
                PasswordHash = "AQAAAAIAAYagAAAAEGwIo8tBSXmHWQHI4OXdkHTEHuAIx2a4tpMxa9kvLdQbvxIj5MAjQdJPvn8iEPQfAg=="
            },
            new Agent
            {
                Id = new Guid("e0000000-0000-0000-0000-000000000002"),
                Name = "Drita Morina",
                Email = "drita@kapitulli.test",
                PasswordHash = "AQAAAAIAAYagAAAAEMxqM/ZjcS/NSQdF9KDhv9d5TqzWxQ8vmgQCQO8WoiVeBmQG9p4eJZVonimpKMUw8g=="
            });
    }
}
