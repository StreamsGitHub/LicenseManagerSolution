using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamLicenseManager.Migrations
{
    /// <inheritdoc />
    public partial class CreateStreamsLicenseRecordModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LicenseFilePath",
                table: "StreamsLicense",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "LicenseFileSize",
                table: "StreamsLicense",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "LicenseStatus",
                table: "StreamsLicense",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseVersion",
                table: "StreamsLicense",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StreamsLicenseRecordId",
                table: "StreamsLicense",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "StreamsLicenseRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicenseExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LicenseCreationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StreamsLicenseRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StreamsLicenseRecord_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StreamsLicenseRecord_SoftwareProduct_ProductId",
                        column: x => x.ProductId,
                        principalTable: "SoftwareProduct",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StreamsLicenseRecord_CustomerId",
                table: "StreamsLicenseRecord",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_StreamsLicenseRecord_ProductId",
                table: "StreamsLicenseRecord",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "LicenseFilePath",
                table: "StreamsLicense");

            migrationBuilder.DropColumn(
                name: "LicenseFileSize",
                table: "StreamsLicense");

            migrationBuilder.DropColumn(
                name: "LicenseStatus",
                table: "StreamsLicense");

            migrationBuilder.DropColumn(
                name: "LicenseVersion",
                table: "StreamsLicense");

            migrationBuilder.DropColumn(
                name: "StreamsLicenseRecordId",
                table: "StreamsLicense");
        }
    }
}
