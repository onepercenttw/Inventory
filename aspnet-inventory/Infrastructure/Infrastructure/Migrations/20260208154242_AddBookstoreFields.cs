using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBookstoreFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOldEdition",
                table: "Product",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SafetyStock",
                table: "Product",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WholesalePrice",
                table: "Product",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOldEdition",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "SafetyStock",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "WholesalePrice",
                table: "Product");
        }
    }
}
