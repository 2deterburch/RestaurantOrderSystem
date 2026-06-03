using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.ViewModels;

public class CustomersViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;
    private Customer? _selectedCustomer;

    public CustomersViewModel(RestaurantDbContext context)
    {
        _context = context;
        NewCommand = new RelayCommand(_ => SelectedCustomer = new Customer());
        AddCommand = new AsyncRelayCommand(_ => AddAsync());
        SaveCommand = new AsyncRelayCommand(_ => SaveAsync(), _ => SelectedCustomer is not null);
        DeleteCommand = new AsyncRelayCommand(_ => DeleteAsync(), _ => SelectedCustomer is not null);
    }

    public ObservableCollection<Customer> Customers { get; } = new();
    public ObservableCollection<Order> OrderHistory { get; } = new();

    public Customer? SelectedCustomer
    {
        get => _selectedCustomer;
        set
        {
            if (SetProperty(ref _selectedCustomer, value))
            {
                RaiseCommandStates();
                _ = LoadHistoryAsync();
            }
        }
    }

    public ICommand NewCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public async Task LoadAsync()
    {
        Customers.Clear();

        var customers = await _context.Customers
            .OrderBy(customer => customer.FullName)
            .ToListAsync();

        foreach (var customer in customers)
        {
            Customers.Add(customer);
        }
    }

    private async Task LoadHistoryAsync()
    {
        OrderHistory.Clear();
        if (SelectedCustomer is null || SelectedCustomer.Id == 0)
        {
            return;
        }

        var orders = await _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Table)
            .Include(order => order.Items)
            .ThenInclude(item => item.Dish)
            .Where(order => order.CustomerId == SelectedCustomer.Id)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync();

        foreach (var order in orders)
        {
            OrderHistory.Add(order);
        }
    }

    private async Task AddAsync()
    {
        if (SelectedCustomer is null || !Validate(SelectedCustomer))
        {
            return;
        }

        _context.Customers.Add(SelectedCustomer);
        await _context.SaveChangesAsync();
        MessageBox.Show("Клієнта додано.", "Клієнти", MessageBoxButton.OK, MessageBoxImage.Information);
        await LoadAsync();
    }

    private async Task SaveAsync()
    {
        if (SelectedCustomer is null || !Validate(SelectedCustomer))
        {
            return;
        }

        await _context.SaveChangesAsync();
        MessageBox.Show("Клієнта збережено.", "Клієнти", MessageBoxButton.OK, MessageBoxImage.Information);
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        if (SelectedCustomer is null)
        {
            return;
        }

        var hasOrders = SelectedCustomer.Id != 0
            && await _context.Orders.AnyAsync(order => order.CustomerId == SelectedCustomer.Id);

        if (hasOrders)
        {
            MessageBox.Show(
                "Неможливо видалити клієнта, оскільки він має історію замовлень.",
                "Видалення клієнта",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var answer = MessageBox.Show(
            $"Видалити клієнта \"{SelectedCustomer.FullName}\"?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        _context.Customers.Remove(SelectedCustomer);
        await _context.SaveChangesAsync();
        SelectedCustomer = null;
        OrderHistory.Clear();
        await LoadAsync();
    }

    private static bool Validate(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.FullName) || string.IsNullOrWhiteSpace(customer.Phone))
        {
            MessageBox.Show(
                "Ім'я та телефон клієнта є обов'язковими.",
                "Валідація",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void RaiseCommandStates()
    {
        if (SaveCommand is AsyncRelayCommand saveCommand)
        {
            saveCommand.RaiseCanExecuteChanged();
        }

        if (DeleteCommand is AsyncRelayCommand deleteCommand)
        {
            deleteCommand.RaiseCanExecuteChanged();
        }
    }
}
