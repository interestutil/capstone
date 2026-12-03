using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartWarehouse.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SupportPerWorkerShelfLeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LedSlot",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ShelfLeds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShelfId = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    WorkerSlot = table.Column<int>(type: "int", nullable: false),
                    LedIndex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShelfLeds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShelfLeds_Shelves_ShelfId",
                        column: x => x.ShelfId,
                        principalTable: "Shelves",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ShelfLeds",
                columns: new[] { "Id", "DeviceId", "LedIndex", "ShelfId", "WorkerSlot" },
                values: new object[,]
                {
                    { 1, "esp32-1", 0, 1, 0 },
                    { 2, "esp32-1", 1, 1, 1 },
                    { 3, "esp32-1", 2, 2, 0 },
                    { 4, "esp32-1", 3, 2, 1 },
                    { 5, "esp32-1", 4, 3, 0 },
                    { 6, "esp32-1", 5, 3, 1 },
                    { 7, "esp32-1", 6, 4, 0 },
                    { 8, "esp32-1", 7, 4, 1 },
                    { 9, "esp32-1", 8, 5, 0 },
                    { 10, "esp32-1", 9, 5, 1 },
                    { 11, "esp32-1", 10, 6, 0 },
                    { 12, "esp32-1", 11, 6, 1 }
                });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Level", "NodeId", "OnHand", "ProductId", "ProductTypeId", "Rack" },
                values: new object[] { "R1-L3", 3, 5, 12, 2, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Level", "NodeId", "ProductTypeId", "Rack" },
                values: new object[] { "R1-L4", 4, 6, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Level", "NodeId", "OnHand", "ProductId" },
                values: new object[] { "R2-L1", 1, 7, 18, 3 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Level", "MaxCapacity", "NodeId", "OnHand", "ProductId", "ProductTypeId", "Rack" },
                values: new object[] { "R2-L2", 2, 24, 8, 0, null, 2, 2 });

            migrationBuilder.InsertData(
                table: "Shelves",
                columns: new[] { "Id", "Code", "Committed", "LedDeviceId", "LedIndex", "Level", "MaxCapacity", "NodeId", "OnHand", "ProductId", "ProductTypeId", "Rack" },
                values: new object[,]
                {
                    { 7, "R2-L3", 0, "esp32-1", 6, 3, 24, 9, 10, 4, 2, 2 },
                    { 8, "R2-L4", 0, "esp32-1", 7, 4, 24, 10, 0, null, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "ShelfLeds",
                columns: new[] { "Id", "DeviceId", "LedIndex", "ShelfId", "WorkerSlot" },
                values: new object[,]
                {
                    { 13, "esp32-1", 12, 7, 0 },
                    { 14, "esp32-1", 13, 7, 1 },
                    { 15, "esp32-1", 14, 8, 0 },
                    { 16, "esp32-1", 15, 8, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ShelfLeds_DeviceId_LedIndex",
                table: "ShelfLeds",
                columns: new[] { "DeviceId", "LedIndex" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShelfLeds_ShelfId_WorkerSlot",
                table: "ShelfLeds",
                columns: new[] { "ShelfId", "WorkerSlot" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ShelfLeds");

            migrationBuilder.DeleteData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "LedSlot",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Level", "NodeId", "OnHand", "ProductId", "ProductTypeId", "Rack" },
                values: new object[] { "R2-L1", 1, 7, 18, 3, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Level", "NodeId", "ProductTypeId", "Rack" },
                values: new object[] { "R2-L2", 2, 8, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Level", "NodeId", "OnHand", "ProductId" },
                values: new object[] { "R2-L3", 3, 9, 10, 4 });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Level", "MaxCapacity", "NodeId", "OnHand", "ProductId", "ProductTypeId", "Rack" },
                values: new object[] { "R3-L1", 1, 16, 10, 8, 2, 1, 3 });
        }
    }
}
