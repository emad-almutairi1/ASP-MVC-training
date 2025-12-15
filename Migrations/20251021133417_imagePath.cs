using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2mvc.Migrations
{
    /// <inheritdoc />
    public partial class imagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "imagesPath",
                table: "Items",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "imagesPath",
                table: "Items");
        }
    }
}
