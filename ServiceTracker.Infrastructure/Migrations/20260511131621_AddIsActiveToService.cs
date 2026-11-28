using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceTracker.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "Services",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isActive",
                table: "Services");
        }
    }
}
