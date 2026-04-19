using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LogisticAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateShippingRateRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ShippingRates_FromProvinceId",
                table: "ShippingRates",
                column: "FromProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingRates_ToProvinceId",
                table: "ShippingRates",
                column: "ToProvinceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ShippingRates_Provinces_FromProvinceId",
                table: "ShippingRates",
                column: "FromProvinceId",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ShippingRates_Provinces_ToProvinceId",
                table: "ShippingRates",
                column: "ToProvinceId",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ShippingRates_Provinces_FromProvinceId",
                table: "ShippingRates");

            migrationBuilder.DropForeignKey(
                name: "FK_ShippingRates_Provinces_ToProvinceId",
                table: "ShippingRates");

            migrationBuilder.DropIndex(
                name: "IX_ShippingRates_FromProvinceId",
                table: "ShippingRates");

            migrationBuilder.DropIndex(
                name: "IX_ShippingRates_ToProvinceId",
                table: "ShippingRates");
        }
    }
}
