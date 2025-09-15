using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamLicenseManager.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAndParticipant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberOfAdmins",
                table: "StreamsLicenseRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NumberOfParticipants",
                table: "StreamsLicenseRecord",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfAdmins",
                table: "StreamsLicenseRecord");

            migrationBuilder.DropColumn(
                name: "NumberOfParticipants",
                table: "StreamsLicenseRecord");
        }
    }
}
