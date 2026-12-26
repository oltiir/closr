using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Closr.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomersTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "customers");

            migrationBuilder.CreateTable(
                name: "customers",
                schema: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    merged_into_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                    table.ForeignKey(
                        name: "FK_customers_customers_merged_into_id",
                        column: x => x.merged_into_id,
                        principalSchema: "customers",
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "channel_identities",
                schema: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    handle = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_channel_identities", x => x.id);
                    table.ForeignKey(
                        name: "FK_channel_identities_customers_customer_id",
                        column: x => x.customer_id,
                        principalSchema: "customers",
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "merge_suggestions",
                schema: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    duplicate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    matched_on = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_merge_suggestions", x => x.id);
                    table.ForeignKey(
                        name: "FK_merge_suggestions_customers_customer_id",
                        column: x => x.customer_id,
                        principalSchema: "customers",
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_merge_suggestions_customers_duplicate_id",
                        column: x => x.duplicate_id,
                        principalSchema: "customers",
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "risk_flags",
                schema: "customers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    order_number = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_risk_flags", x => x.id);
                    table.ForeignKey(
                        name: "FK_risk_flags_customers_customer_id",
                        column: x => x.customer_id,
                        principalSchema: "customers",
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "customers",
                table: "customers",
                columns: new[] { "id", "email", "merged_into_id", "name", "phone" },
                values: new object[,]
                {
                    { new Guid("0a000000-0000-0000-0000-000000000001"), null, null, "Arta Krasniqi", "044000111" },
                    { new Guid("0a000000-0000-0000-0000-000000000002"), null, null, "Liridona Berisha", "045000333" },
                    { new Guid("0a000000-0000-0000-0000-000000000003"), null, null, "Blerim Gashi", "049000222" },
                    { new Guid("0a000000-0000-0000-0000-000000000004"), null, null, "blerim_g", null }
                });

            migrationBuilder.InsertData(
                schema: "customers",
                table: "channel_identities",
                columns: new[] { "id", "channel", "customer_id", "handle" },
                values: new object[,]
                {
                    { new Guid("1a000000-0000-0000-0000-000000000001"), "Instagram", new Guid("0a000000-0000-0000-0000-000000000001"), "@arta.reads" },
                    { new Guid("1a000000-0000-0000-0000-000000000002"), "Facebook", new Guid("0a000000-0000-0000-0000-000000000002"), "Liridona Berisha" },
                    { new Guid("1a000000-0000-0000-0000-000000000003"), "WhatsApp", new Guid("0a000000-0000-0000-0000-000000000003"), "+383 49 000 222" },
                    { new Guid("1a000000-0000-0000-0000-000000000004"), "Instagram", new Guid("0a000000-0000-0000-0000-000000000004"), "@blerim_g" }
                });

            migrationBuilder.InsertData(
                schema: "customers",
                table: "risk_flags",
                columns: new[] { "id", "created_at", "customer_id", "order_number", "reason" },
                values: new object[] { new Guid("0f000000-0000-0000-0000-000000000001"), new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("0a000000-0000-0000-0000-000000000001"), 1038, "Refused order #1038" });

            migrationBuilder.CreateIndex(
                name: "IX_channel_identities_channel_handle",
                schema: "customers",
                table: "channel_identities",
                columns: new[] { "channel", "handle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_channel_identities_customer_id",
                schema: "customers",
                table: "channel_identities",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_customers_merged_into_id",
                schema: "customers",
                table: "customers",
                column: "merged_into_id");

            migrationBuilder.CreateIndex(
                name: "IX_merge_suggestions_customer_id",
                schema: "customers",
                table: "merge_suggestions",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_merge_suggestions_duplicate_id",
                schema: "customers",
                table: "merge_suggestions",
                column: "duplicate_id");

            migrationBuilder.CreateIndex(
                name: "IX_risk_flags_customer_id",
                schema: "customers",
                table: "risk_flags",
                column: "customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "channel_identities",
                schema: "customers");

            migrationBuilder.DropTable(
                name: "merge_suggestions",
                schema: "customers");

            migrationBuilder.DropTable(
                name: "risk_flags",
                schema: "customers");

            migrationBuilder.DropTable(
                name: "customers",
                schema: "customers");
        }
    }
}
