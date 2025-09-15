using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamLicenseManager.Migrations
{
    /// <inheritdoc />
    public partial class CreateStreamsLicenseRecordModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StreamsLicenseRecord_Customer_CustomerId",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropForeignKey(
                name: "FK_StreamsLicenseRecord_SoftwareProduct_ProductId",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropIndex(
                name: "IX_StreamsLicenseRecord_CustomerId",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropIndex(
                name: "IX_StreamsLicenseRecord_ProductId",
                table: "StreamsLicenseRecord");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StreamsLicenseRecord_CustomerId",
                table: "StreamsLicenseRecord",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_StreamsLicenseRecord_ProductId",
                table: "StreamsLicenseRecord",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_StreamsLicenseRecord_Customer_CustomerId",
                table: "StreamsLicenseRecord",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StreamsLicenseRecord_SoftwareProduct_ProductId",
                table: "StreamsLicenseRecord",
                column: "ProductId",
                principalTable: "SoftwareProduct",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
