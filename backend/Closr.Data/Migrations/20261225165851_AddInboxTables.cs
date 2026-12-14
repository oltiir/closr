using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Closr.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInboxTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "inbox");

            migrationBuilder.CreateTable(
                name: "agents",
                schema: "inbox",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_agents", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "conversations",
                schema: "inbox",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel = table.Column<string>(type: "text", nullable: false),
                    handle = table.Column<string>(type: "text", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_name = table.Column<string>(type: "text", nullable: false),
                    customer_is_risky = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    hand_off_reason = table.Column<string>(type: "text", nullable: true),
                    assistant_replies = table.Column<int>(type: "integer", nullable: false),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversations", x => x.id);
                    table.ForeignKey(
                        name: "FK_conversations_agents_agent_id",
                        column: x => x.agent_id,
                        principalSchema: "inbox",
                        principalTable: "agents",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "messages",
                schema: "inbox",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sender = table.Column<string>(type: "text", nullable: false),
                    text = table.Column<string>(type: "text", nullable: false),
                    sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_messages", x => x.id);
                    table.ForeignKey(
                        name: "FK_messages_conversations_conversation_id",
                        column: x => x.conversation_id,
                        principalSchema: "inbox",
                        principalTable: "conversations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "inbox",
                table: "agents",
                columns: new[] { "id", "email", "name", "password_hash" },
                values: new object[,]
                {
                    { new Guid("e0000000-0000-0000-0000-000000000001"), "era@kapitulli.test", "Era Hoxha", "AQAAAAIAAYagAAAAEGwIo8tBSXmHWQHI4OXdkHTEHuAIx2a4tpMxa9kvLdQbvxIj5MAjQdJPvn8iEPQfAg==" },
                    { new Guid("e0000000-0000-0000-0000-000000000002"), "drita@kapitulli.test", "Drita Morina", "AQAAAAIAAYagAAAAEMxqM/ZjcS/NSQdF9KDhv9d5TqzWxQ8vmgQCQO8WoiVeBmQG9p4eJZVonimpKMUw8g==" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_agents_email",
                schema: "inbox",
                table: "agents",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_conversations_agent_id",
                schema: "inbox",
                table: "conversations",
                column: "agent_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversations_channel_handle",
                schema: "inbox",
                table: "conversations",
                columns: new[] { "channel", "handle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_messages_conversation_id",
                schema: "inbox",
                table: "messages",
                column: "conversation_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "messages",
                schema: "inbox");

            migrationBuilder.DropTable(
                name: "conversations",
                schema: "inbox");

            migrationBuilder.DropTable(
                name: "agents",
                schema: "inbox");
        }
    }
}
