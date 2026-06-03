using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrderSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixImagesFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                keyValue: 4,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/steak.png");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/margarita.png");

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
                keyValue: 4,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/steak.jpeg");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/margarita.jpg");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImagePath",
                value: "pack://application:,,,/Resources/Images/cheesecake.jpg");
        }
    }
}
