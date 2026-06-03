using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrderSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateImageFileNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/carbonara.jpg");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/caesar.jpg");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/margarita.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/carbonara.png");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/caesar.png");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/margarita.png");
        }
    }
}
