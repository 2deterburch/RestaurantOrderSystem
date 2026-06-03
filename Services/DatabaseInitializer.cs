using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Data;

namespace RestaurantOrderSystem.Services;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(RestaurantDbContext context)
    {
        // Для курсової зручно автоматично створювати базу під час першого запуску.
        // Якщо потрібна демонстрація міграцій, використайте команду dotnet ef database update.
        await context.Database.MigrateAsync();
    }
}
