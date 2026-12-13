using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Closr.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrdersTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "orders");

            migrationBuilder.CreateTable(
                name: "orders",
                schema: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'1047', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                schema: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    series = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    volume = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    stock = table.Column<int>(type: "integer", nullable: false),
                    photo_url = table.Column<string>(type: "text", nullable: true),
                    post_url = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.id);
                    table.CheckConstraint("ck_products_stock", "stock >= 0");
                });

            migrationBuilder.CreateTable(
                name: "order_items",
                schema: "orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    unit_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_items", x => x.id);
                    table.CheckConstraint("ck_order_items_quantity", "quantity > 0");
                    table.ForeignKey(
                        name: "FK_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalSchema: "orders",
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_items_products_product_id",
                        column: x => x.product_id,
                        principalSchema: "orders",
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "orders",
                table: "orders",
                columns: new[] { "id", "address", "created_at", "customer_id", "number", "phone", "status", "total" },
                values: new object[,]
                {
                    { new Guid("0c000000-0000-0000-0000-000000001038"), "Rr. Demo 1, Prishtinë", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("0a000000-0000-0000-0000-000000000001"), 1038, "+383 44 000 111", "Refused", 7.50m },
                    { new Guid("0c000000-0000-0000-0000-000000001044"), "Rr. Demo 2, Prizren", new DateTime(2026, 12, 17, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("0a000000-0000-0000-0000-000000000003"), 1044, "+383 49 000 222", "WithCourier", 7.50m },
                    { new Guid("0c000000-0000-0000-0000-000000001045"), "Rr. Demo 3, Pejë", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("0a000000-0000-0000-0000-000000000002"), 1045, "+383 45 000 333", "Delivered", 7.50m },
                    { new Guid("0c000000-0000-0000-0000-000000001046"), "Rr. Demo 3, Pejë", new DateTime(2026, 12, 20, 10, 0, 0, 0, DateTimeKind.Utc), new Guid("0a000000-0000-0000-0000-000000000002"), 1046, "+383 45 000 333", "Confirmed", 8.00m }
                });

            migrationBuilder.InsertData(
                schema: "orders",
                table: "products",
                columns: new[] { "id", "photo_url", "post_url", "price", "series", "stock", "volume" },
                values: new object[,]
                {
                    { new Guid("0b000000-0000-0000-0000-000000000101"), "/covers/one-piece-1.svg", "https://example.com/posts/one-piece-1", 7.50m, "One Piece", 5, 1 },
                    { new Guid("0b000000-0000-0000-0000-000000000102"), "/covers/one-piece-2.svg", "https://example.com/posts/one-piece-2", 7.50m, "One Piece", 3, 2 },
                    { new Guid("0b000000-0000-0000-0000-000000000103"), "/covers/one-piece-3.svg", "https://example.com/posts/one-piece-3", 7.50m, "One Piece", 4, 3 },
                    { new Guid("0b000000-0000-0000-0000-000000000104"), "/covers/one-piece-4.svg", "https://example.com/posts/one-piece-4", 7.50m, "One Piece", 2, 4 },
                    { new Guid("0b000000-0000-0000-0000-000000000201"), "/covers/naruto-1.svg", "https://example.com/posts/naruto-1", 7.50m, "Naruto", 4, 1 },
                    { new Guid("0b000000-0000-0000-0000-000000000202"), "/covers/naruto-2.svg", "https://example.com/posts/naruto-2", 7.50m, "Naruto", 6, 2 },
                    { new Guid("0b000000-0000-0000-0000-000000000203"), "/covers/naruto-3.svg", "https://example.com/posts/naruto-3", 7.50m, "Naruto", 0, 3 },
                    { new Guid("0b000000-0000-0000-0000-000000000204"), "/covers/naruto-4.svg", "https://example.com/posts/naruto-4", 7.50m, "Naruto", 3, 4 },
                    { new Guid("0b000000-0000-0000-0000-000000000301"), "/covers/attack-on-titan-1.svg", "https://example.com/posts/attack-on-titan-1", 8.00m, "Attack on Titan", 1, 1 },
                    { new Guid("0b000000-0000-0000-0000-000000000302"), "/covers/attack-on-titan-2.svg", "https://example.com/posts/attack-on-titan-2", 8.00m, "Attack on Titan", 4, 2 },
                    { new Guid("0b000000-0000-0000-0000-000000000303"), "/covers/attack-on-titan-3.svg", "https://example.com/posts/attack-on-titan-3", 8.00m, "Attack on Titan", 0, 3 },
                    { new Guid("0b000000-0000-0000-0000-000000000304"), "/covers/attack-on-titan-4.svg", "https://example.com/posts/attack-on-titan-4", 8.00m, "Attack on Titan", 2, 4 }
                });

            migrationBuilder.InsertData(
                schema: "orders",
                table: "order_items",
                columns: new[] { "id", "order_id", "product_id", "quantity", "unit_price" },
                values: new object[,]
                {
                    { new Guid("0d000000-0000-0000-0000-000000001038"), new Guid("0c000000-0000-0000-0000-000000001038"), new Guid("0b000000-0000-0000-0000-000000000202"), 1, 7.50m },
                    { new Guid("0d000000-0000-0000-0000-000000001044"), new Guid("0c000000-0000-0000-0000-000000001044"), new Guid("0b000000-0000-0000-0000-000000000201"), 1, 7.50m },
                    { new Guid("0d000000-0000-0000-0000-000000001045"), new Guid("0c000000-0000-0000-0000-000000001045"), new Guid("0b000000-0000-0000-0000-000000000101"), 1, 7.50m },
                    { new Guid("0d000000-0000-0000-0000-000000001046"), new Guid("0c000000-0000-0000-0000-000000001046"), new Guid("0b000000-0000-0000-0000-000000000302"), 1, 8.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id",
                schema: "orders",
                table: "order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_product_id",
                schema: "orders",
                table: "order_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_customer_id",
                schema: "orders",
                table: "orders",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_number",
                schema: "orders",
                table: "orders",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_series_volume",
                schema: "orders",
                table: "products",
                columns: new[] { "series", "volume" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_items",
                schema: "orders");

            migrationBuilder.DropTable(
                name: "orders",
                schema: "orders");

            migrationBuilder.DropTable(
                name: "products",
                schema: "orders");
        }
    }
}
