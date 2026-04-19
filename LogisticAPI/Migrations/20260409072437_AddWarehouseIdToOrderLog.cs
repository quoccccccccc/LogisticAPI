using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseIdToOrderLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WarehouseId",
                table: "OrderLogs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderLogs_WarehouseId",
                table: "OrderLogs",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderLogs_Warehouses_WarehouseId",
                table: "OrderLogs",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderLogs_Warehouses_WarehouseId",
                table: "OrderLogs");

            migrationBuilder.DropIndex(
                name: "IX_OrderLogs_WarehouseId",
                table: "OrderLogs");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "OrderLogs");
        }
    }
}
