using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Services;
using RestaurantOrderSystem.ViewModels;

namespace RestaurantOrderSystem;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var options = new DbContextOptionsBuilder<RestaurantDbContext>()
            .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            .Options;

        var context = new RestaurantDbContext(options);
        await DatabaseInitializer.InitializeAsync(context);

        var window = new MainWindow
        {
            DataContext = new MainViewModel(context)
        };

        window.Show();
    }
}
