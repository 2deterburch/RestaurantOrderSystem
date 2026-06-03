using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrderSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixImagePathsFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/cheesecake.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/cheesecake.png");
        }
    }
}
