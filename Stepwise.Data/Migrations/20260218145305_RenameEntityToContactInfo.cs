using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stepwise.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameEntityToContactInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Province",
                table: "Addresses",
                newName: "County");

            migrationBuilder.RenameColumn(
                name: "District",
                table: "Addresses",
                newName: "City");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "County",
                table: "Addresses",
                newName: "Province");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Addresses",
                newName: "District");
        }
    }
}
