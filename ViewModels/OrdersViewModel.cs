using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;
using RestaurantOrderSystem.Services;

namespace RestaurantOrderSystem.ViewModels;

public class OrdersViewModel : BaseViewModel
{
    private static readonly CultureInfo UkrainianCulture = new("uk-UA");
    private readonly RestaurantDbContext _context;
    private readonly AuthService _authService;
    private readonly AsyncRelayCommand _saveCommand;
    private Order? _selectedOrder;
    private Dish? _selectedDish;
    private Customer? _selectedCustomer;
    private RestaurantTable? _selectedTable;
    private string? _selectedStatusFilter;
    private string? _selectedStatus;
    private string _searchText = string.Empty;
    private int _quantity = 1;

    public OrdersViewModel(RestaurantDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;

        NewCommand = new RelayCommand(_ => CreateDraft());
        _saveCommand = new AsyncRelayCommand(_ => SaveAsync(), _ => CanSaveOrder());
        SaveCommand = _saveCommand;
        DeleteCommand = new AsyncRelayCommand(_ => DeleteAsync(), _ => SelectedOrder is not null);
        AddItemCommand = new RelayCommand(_ => AddItem(), _ => SelectedOrder is not null && SelectedDish is not null);
        RemoveItemCommand = new RelayCommand(item => RemoveItem(item as OrderItem), item => item is OrderItem);
        RefreshCommand = new AsyncRelayCommand(_ => LoadAsync());
        ClearFilterCommand = new AsyncRelayCommand(_ =>
        {
            SearchText = string.Empty;
            SelectedStatusFilter = null;
            return LoadAsync();
        });
    }

    public ObservableCollection<Order> Orders { get; } = new();
    public ObservableCollection<OrderItem> DraftItems { get; } = new();
    public ObservableCollection<Dish> Dishes { get; } = new();
    public ObservableCollection<Customer> Customers { get; } = new();
    public ObservableCollection<RestaurantTable> Tables { get; } = new();

    public ObservableCollection<string> Statuses { get; set; } = new()
    {
        "Нове",
        "В процесі",
        "Завершено",
        "Скасовано"
    };

    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            if (SetProperty(ref _selectedOrder, value))
            {
                DraftItems.Clear();
                if (value?.Items is not null)
                {
                    foreach (var item in value.Items)
                    {
                        DraftItems.Add(item);
                    }
                }

                SelectedCustomer = Customers.FirstOrDefault(customer => customer.Id == value?.CustomerId);
                SelectedTable = Tables.FirstOrDefault(table => table.Id == value?.TableId);
                SelectedStatus = value is null ? null : ToUkrainianStatus(value.Status);
                NotifyOrderStateChanged();
            }
        }
    }

    public Customer? SelectedCustomer
    {
        get => _selectedCustomer;
        set
        {
            if (SetProperty(ref _selectedCustomer, value))
            {
                RaiseSaveCanExecuteChanged();
            }
        }
    }

    public RestaurantTable? SelectedTable
    {
        get => _selectedTable;
        set
        {
            if (SetProperty(ref _selectedTable, value))
            {
                RaiseSaveCanExecuteChanged();
            }
        }
    }

    public Dish? SelectedDish
    {
        get => _selectedDish;
        set => SetProperty(ref _selectedDish, value);
    }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, Math.Max(1, value));
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public string? SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set => SetProperty(ref _selectedStatusFilter, value);
    }

    public string? SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
            {
                RaiseSaveCanExecuteChanged();
            }
        }
    }
    public decimal CurrentOrderTotal => DraftItems.Sum(item => item.LineTotal);
    public decimal TotalAmount => CurrentOrderTotal;
    public string TotalAmountDisplay => $"{CurrentOrderTotal.ToString("N2", UkrainianCulture)} грн";
    public ICommand NewCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand AddItemCommand { get; }
    public ICommand RemoveItemCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand ClearFilterCommand { get; }
    public async Task LoadAsync()
    {
        await LoadLookupsAsync();

        var query = _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Table)
            .Include(order => order.User)
            .Include(order => order.Items)
            .ThenInclude(item => item.Dish)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var text = SearchText.Trim();
            query = query.Where(order =>
                order.Id.ToString().Contains(text) ||
                order.Customer!.FullName.Contains(text) ||
                order.Table!.Number.ToString().Contains(text));
        }

        if (!string.IsNullOrWhiteSpace(SelectedStatusFilter))
        {
            var status = FromUkrainianStatus(SelectedStatusFilter);
            query = query.Where(order => order.Status == status);
        }

        Orders.Clear();
        var orders = await query.OrderByDescending(order => order.CreatedAt).ToListAsync();
        foreach (var order in orders)
        {
            Orders.Add(order);
        }
    }

    private async Task LoadLookupsAsync()
    {
        Dishes.Clear();
        Customers.Clear();
        Tables.Clear();

        foreach (var dish in await _context.Dishes.Where(dish => dish.IsAvailable).OrderBy(dish => dish.Name).ToListAsync())
        {
            Dishes.Add(dish);
        }

        foreach (var customer in await _context.Customers.OrderBy(customer => customer.FullName).ToListAsync())
        {
            Customers.Add(customer);
        }

        foreach (var table in await _context.Tables.OrderBy(table => table.Number).ToListAsync())
        {
            Tables.Add(table);
        }
    }

    private void CreateDraft()
    {
        SelectedOrder = new Order
        {
            Status = OrderStatus.New,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        SelectedStatus = "Нове";
        SelectedCustomer = Customers.FirstOrDefault();
        SelectedTable = Tables.FirstOrDefault(table => table.Status == TableStatus.Free) ?? Tables.FirstOrDefault();
        DraftItems.Clear();
        NotifyOrderStateChanged();
    }

    private void AddItem()
    {
        if (SelectedDish is null)
        {
            return;
        }

        var item = new OrderItem
        {
            DishId = SelectedDish.Id,
            Dish = SelectedDish,
            Quantity = Quantity,
            UnitPrice = SelectedDish.Price,
            LineTotal = SelectedDish.Price * Quantity
        };

        DraftItems.Add(item);
        NotifyOrderStateChanged();
    }

    private void RemoveItem(OrderItem? item)
    {
        if (item is null)
        {
            return;
        }

        DraftItems.Remove(item);
        NotifyOrderStateChanged();
    }

    private bool CanSaveOrder()
    {
        return SelectedOrder is not null &&
               SelectedCustomer is not null &&
               SelectedTable is not null &&
               !string.IsNullOrWhiteSpace(SelectedStatus) &&
               DraftItems.Count > 0;
    }

    private async Task SaveAsync()
    {
        if (!CanSaveOrder())
        {
            MessageBox.Show("Оберіть клієнта, столик, статус і додайте хоча б одну страву.", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var status = FromUkrainianStatus(SelectedStatus);
        var now = DateTime.Now;
        if (SelectedOrder!.Id == 0)
        {
            var newOrder = new Order
            {
                CustomerId = SelectedCustomer!.Id,
                TableId = SelectedTable!.Id,
                UserId = _authService.CurrentUser?.Id ?? 1,
                Status = status,
                CreatedAt = now,
                UpdatedAt = now,
                TotalAmount = CurrentOrderTotal,
                Items = DraftItems.Select(item => new OrderItem
                {
                    DishId = item.DishId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.LineTotal
                }).ToList()
            };

            _context.Orders.Add(newOrder);
        }
        else
        {
            var existing = await _context.Orders
                .Include(order => order.Items)
                .FirstAsync(order => order.Id == SelectedOrder.Id);

            existing.CustomerId = SelectedCustomer!.Id;
            existing.TableId = SelectedTable!.Id;
            existing.UserId = _authService.CurrentUser?.Id ?? existing.UserId;
            existing.Status = status;
            existing.UpdatedAt = now;
            existing.TotalAmount = CurrentOrderTotal;

            _context.OrderItems.RemoveRange(existing.Items);
            existing.Items = DraftItems.Select(item => new OrderItem
            {
                DishId = item.DishId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal
            }).ToList();
        }
        SelectedTable!.Status = status is OrderStatus.Completed or OrderStatus.Cancelled
            ? TableStatus.Free
            : TableStatus.Occupied;

        await _context.SaveChangesAsync();
        await LoadAsync();
        ClearOrderForm();
        MessageBox.Show("Замовлення збережено", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async Task DeleteAsync()
    {
        if (SelectedOrder is null)
        {
            return;
        }

        var answer = MessageBox.Show($"Видалити замовлення №{SelectedOrder.Id}?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        _context.Orders.Remove(SelectedOrder);
        await _context.SaveChangesAsync();
        ClearOrderForm();
        await LoadAsync();
    }

    private void ClearOrderForm()
    {
        _selectedOrder = null;
        _selectedCustomer = null;
        _selectedTable = null;
        _selectedStatus = null;
        DraftItems.Clear();

        OnPropertyChanged(nameof(SelectedOrder));
        OnPropertyChanged(nameof(SelectedCustomer));
        OnPropertyChanged(nameof(SelectedTable));
        OnPropertyChanged(nameof(SelectedStatus));
        NotifyOrderStateChanged();
    }

    private void NotifyOrderStateChanged()
    {
        OnPropertyChanged(nameof(CurrentOrderTotal));
        OnPropertyChanged(nameof(TotalAmount));
        OnPropertyChanged(nameof(TotalAmountDisplay));
        RaiseSaveCanExecuteChanged();
    }

    private void RaiseSaveCanExecuteChanged()
    {
        _saveCommand.RaiseCanExecuteChanged();
    }

    private static string ToUkrainianStatus(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.New => "Нове",
            OrderStatus.InProgress => "В процесі",
            OrderStatus.Completed => "Завершено",
            OrderStatus.Cancelled => "Скасовано",
            _ => "Нове"
        };
    }

    private static OrderStatus FromUkrainianStatus(string? status)
    {
        return status switch
        {
            "Нове" => OrderStatus.New,
            "В процесі" => OrderStatus.InProgress,
            "Завершено" => OrderStatus.Completed,
            "Скасовано" => OrderStatus.Cancelled,
            _ => OrderStatus.New
        };
    }
}
