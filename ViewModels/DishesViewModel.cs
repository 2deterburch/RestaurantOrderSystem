using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.ViewModels;

public class DishesViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;

    private Dish? _selectedDish;
    private string _selectedCategory = "Усі";
    private string _searchText = string.Empty;

    public DishesViewModel(RestaurantDbContext context)
    {
        _context = context;

        AddCommand = new AsyncRelayCommand(_ => AddAsync());

        SaveCommand = new AsyncRelayCommand(
            _ => SaveAsync(),
            _ => SelectedDish is not null);

        DeleteCommand = new AsyncRelayCommand(
            DeleteAsync,
            parameter => SelectedDish is not null || parameter is Dish);

        NewCommand = new RelayCommand(_ =>
            SelectedDish = new Dish
            {
                Category = "Нова категорія",
                ImagePath = "pack://application:,,,/Resources/Images/placeholder.png",
                IsAvailable = true
            });

        SelectDishCommand = new RelayCommand(
            dish => SelectedDish = dish as Dish,
            dish => dish is Dish);
    }

    public ObservableCollection<Dish> Dishes { get; } = new();

    public ObservableCollection<Dish> FilteredDishes { get; } = new();

    public ObservableCollection<string> Categories { get; } = new()
    {
        "Усі",
        "Бургери",
        "Гарячі страви",
        "Десерти",
        "Напої",
        "Паста",
        "Піца",
        "Салати",
        "Суші"
    };

    public Dish? SelectedDish
    {
        get => _selectedDish;
        set => SetProperty(ref _selectedDish, value);
    }

    public string SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                ApplyFilter();
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public ICommand AddCommand { get; }

    public ICommand SaveCommand { get; }

    public ICommand DeleteCommand { get; }

    public ICommand NewCommand { get; }

    public ICommand SelectDishCommand { get; }

    public async Task LoadAsync()
    {
        Dishes.Clear();

        var dishes = await _context.Dishes
            .OrderBy(dish => dish.Category)
            .ThenBy(dish => dish.Name)
            .ToListAsync();

        foreach (var dish in dishes)
        {
            if (!string.IsNullOrWhiteSpace(dish.ImagePath))
            {
                if (!dish.ImagePath.StartsWith("pack://application:,,,"))
                {
                    var fileName = System.IO.Path.GetFileName(dish.ImagePath);

                    dish.ImagePath =
                        $"pack://application:,,,/Resources/Images/{fileName}";
                }
            }
            else
            {
                dish.ImagePath =
                    "pack://application:,,,/Resources/Images/placeholder.png";
            }

            Dishes.Add(dish);
        }

        ApplyFilter();
    }

    public void ApplyFilter()
    {
        var query = Dishes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SelectedCategory)
            && SelectedCategory != "Усі")
        {
            query = query.Where(dish =>
                dish.Category.Equals(
                    SelectedCategory,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var text = SearchText.Trim();

            query = query.Where(dish =>
                dish.Name.Contains(
                    text,
                    StringComparison.OrdinalIgnoreCase));
        }

        FilteredDishes.Clear();

        foreach (var dish in query
                     .OrderBy(dish => dish.Category)
                     .ThenBy(dish => dish.Name))
        {
            FilteredDishes.Add(dish);
        }
    }

    private async Task AddAsync()
    {
        if (SelectedDish is null || !Validate(SelectedDish))
        {
            return;
        }
        NormalizeImagePath(SelectedDish);
        _context.Dishes.Add(SelectedDish);
        await _context.SaveChangesAsync();
        await LoadAsync();
    }

    private async Task SaveAsync()
    {
        if (SelectedDish is null || !Validate(SelectedDish))
        {
            return;
        }
        NormalizeImagePath(SelectedDish);
        await _context.SaveChangesAsync();
        await LoadAsync();
    }

    private async Task DeleteAsync(object? parameter)
    {
        var dish = parameter as Dish ?? SelectedDish;

        if (dish is null)
        {
            return;
        }

        SelectedDish = dish;

        var answer = MessageBox.Show(
            $"Видалити страву \"{dish.Name}\"?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        _context.Dishes.Remove(dish);

        await _context.SaveChangesAsync();

        SelectedDish = null;

        await LoadAsync();
    }

    private static void NormalizeImagePath(Dish dish)
    {
        if (string.IsNullOrWhiteSpace(dish.ImagePath))
        {
            dish.ImagePath =
                "pack://application:,,,/Resources/Images/placeholder.png";

            return;
        }

        if (!dish.ImagePath.StartsWith("pack://application:,,,"))
        {
            var fileName = System.IO.Path.GetFileName(dish.ImagePath);

            dish.ImagePath =
                $"pack://application:,,,/Resources/Images/{fileName}";
        }
    }

    private static bool Validate(Dish dish)
    {
        if (string.IsNullOrWhiteSpace(dish.Name)
            || string.IsNullOrWhiteSpace(dish.Category)
            || dish.Price <= 0)
        {
            MessageBox.Show(
                "Назва, категорія і ціна більше 0 є обов'язковими.",
                "Валідація",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return false;
        }

        return true;
    }
}