using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceTracker.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixIsActiveNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "Services",
                newName: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Services",
                newName: "isActive");
        }
    }
}
