using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamLicenseManager.Migrations
{
    /// <inheritdoc />
    public partial class EditMachineId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MachineId",
                table: "StreamsLicense",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "StreamsLicense");
        }
    }
}
