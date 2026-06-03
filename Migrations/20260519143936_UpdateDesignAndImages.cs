using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantOrderSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDesignAndImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Dishes",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Насичений борщ із яловичиною, сметаною та зеленню.", "Resources/Images/borscht.png", 145m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Паста з беконом, вершковим соусом, жовтком і пармезаном.", "Resources/Images/carbonara.png", 235m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Салат романо, куряче філе, грінки, пармезан і соус цезар.", "Resources/Images/caesar.png", 205m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Соковитий рібай середнього просмаження з ароматним маслом.", "Resources/Images/ribeye.png", 620m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "ImagePath", "Price" },
                values: new object[] { "Освіжаючий домашній лимонад із міксом ягід і м'ятою.", "Resources/Images/berry-lemonade.png", 115m });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "Category", "Description", "ImagePath", "IsAvailable", "Name", "Price" },
                values: new object[,]
                {
                    { 6, "Піца", "Тонке тісто, томатний соус, моцарела та свіжий базилік.", "Resources/Images/margherita.png", true, "Піца Маргарита", 245m },
                    { 7, "Суші", "Роли з лососем, вершковим сиром, огірком та авокадо.", "Resources/Images/philadelphia-sushi.png", true, "Суші Філадельфія", 335m },
                    { 8, "Десерти", "Класичний вершковий чізкейк із ягідним соусом.", "Resources/Images/cheesecake.png", true, "Чізкейк", 155m },
                    { 9, "Напої", "Еспресо з ніжним молоком і тонкою молочною пінкою.", "Resources/Images/latte.png", true, "Лате", 85m },
                    { 10, "Бургери", "Яловича котлета, сир чедер, соус BBQ, карамелізована цибуля.", "Resources/Images/bbq-burger.png", true, "Бургер BBQ", 275m }
                });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 145m, 145m });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 205m, 205m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "TotalAmount",
                value: 350m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Dishes");

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Price" },
                values: new object[] { "Класичний борщ зі сметаною", 120m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Price" },
                values: new object[] { "Паста з беконом, вершками та пармезаном", 210m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Price" },
                values: new object[] { "Салат романо, курка, грінки, соус цезар", 185m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Price" },
                values: new object[] { "Яловичий стейк середнього просмаження", 520m });

            migrationBuilder.UpdateData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "Price" },
                values: new object[] { "Домашній лимонад з ягодами", 95m });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 120m, 120m });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 185m, 185m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "TotalAmount",
                value: 305m);
        }
    }
}
