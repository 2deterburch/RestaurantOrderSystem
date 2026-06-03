using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.ViewModels;

public class TablesViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;
    private RestaurantTable? _selectedTable;
    private string? _selectedStatus;

    public TablesViewModel(RestaurantDbContext context)
    {
        _context = context;
        NewCommand = new RelayCommand(_ => CreateNewTable());
        AddCommand = new AsyncRelayCommand(_ => AddAsync());
        SaveCommand = new AsyncRelayCommand(_ => SaveAsync(), _ => SelectedTable is not null);
        DeleteCommand = new AsyncRelayCommand(_ => DeleteAsync(), _ => SelectedTable is not null);
    }

    public ObservableCollection<RestaurantTable> Tables { get; } = new();

    public ObservableCollection<string> TableStatuses { get; } = new()
    {
        "Вільний",
        "Зайнятий",
        "Зарезервований"
    };

    public RestaurantTable? SelectedTable
    {
        get => _selectedTable;
        set
        {
            if (SetProperty(ref _selectedTable, value))
            {
                SelectedStatus = value is null ? null : ToDisplayStatus(value.Status);
                RaiseCommandStates();
            }
        }
    }

    public string? SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    public ICommand NewCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    public async Task LoadAsync()
    {
        Tables.Clear();
        var tables = await _context.Tables.OrderBy(table => table.Number).ToListAsync();
        foreach (var table in tables)
        {
            Tables.Add(table);
        }
    }

    private void CreateNewTable()
    {
        SelectedTable = new RestaurantTable
        {
            Seats = 4,
            Status = TableStatus.Free
        };
        SelectedStatus = "Вільний";
    }

    private async Task AddAsync()
    {
        if (SelectedTable is null || !Validate(SelectedTable) || !ApplySelectedStatus())
        {
            return;
        }

        _context.Tables.Add(SelectedTable);
        await _context.SaveChangesAsync();
        await LoadAsync();
    }

    private async Task SaveAsync()
    {
        if (SelectedTable is null || !Validate(SelectedTable) || !ApplySelectedStatus())
        {
            return;
        }

        await _context.SaveChangesAsync();
        await LoadAsync();
    }

    private async Task DeleteAsync()
    {
        if (SelectedTable is null)
        {
            return;
        }

        var answer = MessageBox.Show(
            $"Видалити столик №{SelectedTable.Number}?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        _context.Tables.Remove(SelectedTable);
        await _context.SaveChangesAsync();
        SelectedTable = null;
        await LoadAsync();
    }

    private bool ApplySelectedStatus()
    {
        if (SelectedTable is null)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(SelectedStatus))
        {
            MessageBox.Show("Оберіть статус столика.", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        SelectedTable.Status = FromDisplayStatus(SelectedStatus);
        return true;
    }

    private static bool Validate(RestaurantTable table)
    {
        if (table.Number <= 0 || table.Seats <= 0)
        {
            MessageBox.Show(
                "Номер столика і кількість місць мають бути більше 0.",
                "Валідація",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private static string ToDisplayStatus(TableStatus status) => status switch
    {
        TableStatus.Free => "Вільний",
        TableStatus.Occupied => "Зайнятий",
        TableStatus.Reserved => "Зарезервований",
        _ => status.ToString()
    };

    private static TableStatus FromDisplayStatus(string status) => status switch
    {
        "Вільний" => TableStatus.Free,
        "Зайнятий" => TableStatus.Occupied,
        "Зарезервований" => TableStatus.Reserved,
        _ => TableStatus.Free
    };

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
