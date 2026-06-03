using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.ViewModels;

public class AdminViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;
    private int _ordersCount;
    private int _completedOrders;
    private int _activeOrders;
    private decimal _averageCheck;
    private decimal _totalRevenue;

    public AdminViewModel(RestaurantDbContext context)
    {
        _context = context;
    }

    public int OrdersCount
    {
        get => _ordersCount;
        set => SetProperty(ref _ordersCount, value);
    }

    public int CompletedOrders
    {
        get => _completedOrders;
        set => SetProperty(ref _completedOrders, value);
    }

    public int ActiveOrders
    {
        get => _activeOrders;
        set => SetProperty(ref _activeOrders, value);
    }

    public decimal AverageCheck
    {
        get => _averageCheck;
        set => SetProperty(ref _averageCheck, value);
    }

    public decimal TotalRevenue
    {
        get => _totalRevenue;
        set => SetProperty(ref _totalRevenue, value);
    }

    public async Task LoadAsync()
    {
        OrdersCount = await _context.Orders.CountAsync();
        CompletedOrders = await _context.Orders.CountAsync(order => order.Status == OrderStatus.Completed);
        ActiveOrders = await _context.Orders.CountAsync(order => order.Status == OrderStatus.New || order.Status == OrderStatus.InProgress);
        TotalRevenue = await _context.Orders.Where(order => order.Status == OrderStatus.Completed).SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;
        AverageCheck = CompletedOrders == 0 ? 0m : TotalRevenue / CompletedOrders;
    }
}
