using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamLicenseManager.Migrations
{
    /// <inheritdoc />
    public partial class updatelicencerecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LicenseFile",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseFilePath",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseKey",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseStatus",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LicenseVersion",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrivateKeyName",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PrivateKeyPath",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PublicKeyName",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PublicKeyPath",
                table: "StreamsLicenseRecord",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LicenseFile",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "LicenseFilePath",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "LicenseKey",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "LicenseStatus",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "LicenseVersion",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "PrivateKeyName",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "PrivateKeyPath",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "PublicKeyName",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "PublicKeyPath",
                table: "StreamsLicenseRecord");
        }
    }
}
