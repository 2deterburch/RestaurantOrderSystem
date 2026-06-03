using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;
    private int _ordersToday;
    private int _freeTables;
    private int _customersCount;
    private decimal _revenue;

    public DashboardViewModel(RestaurantDbContext context)
    {
        _context = context;
    }

    public int OrdersToday
    {
        get => _ordersToday;
        set => SetProperty(ref _ordersToday, value);
    }

    public int FreeTables
    {
        get => _freeTables;
        set => SetProperty(ref _freeTables, value);
    }

    public int CustomersCount
    {
        get => _customersCount;
        set => SetProperty(ref _customersCount, value);
    }

    public decimal Revenue
    {
        get => _revenue;
        set => SetProperty(ref _revenue, value);
    }

    public async Task LoadAsync()
    {
        var today = DateTime.Today;
        OrdersToday = await _context.Orders.CountAsync(order => order.CreatedAt.Date == today);
        FreeTables = await _context.Tables.CountAsync(table => table.Status == TableStatus.Free);
        CustomersCount = await _context.Customers.CountAsync();
        Revenue = await _context.Orders
            .Where(order => order.Status == OrderStatus.Completed)
            .SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;
    }
}
