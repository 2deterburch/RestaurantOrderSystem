using System.Windows.Input;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;
using RestaurantOrderSystem.Services;

namespace RestaurantOrderSystem.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly RestaurantDbContext _context;
    private readonly AuthService _authService;
    private readonly AsyncRelayCommand _navigateAdminCommand;
    private BaseViewModel? _currentViewModel;
    private bool _isAuthenticated;

    public MainViewModel(RestaurantDbContext context)
    {
        _context = context;
        _authService = new AuthService(context);

        NavigateDashboardCommand = new AsyncRelayCommand(_ => ShowDashboardAsync());
        NavigateOrdersCommand = new AsyncRelayCommand(_ => ShowOrdersAsync());
        NavigateDishesCommand = new AsyncRelayCommand(_ => ShowDishesAsync());
        NavigateTablesCommand = new AsyncRelayCommand(_ => ShowTablesAsync());
        NavigateCustomersCommand = new AsyncRelayCommand(_ => ShowCustomersAsync());
        _navigateAdminCommand = new AsyncRelayCommand(_ => ShowAdminAsync(), _ => IsAdmin);
        NavigateAdminCommand = _navigateAdminCommand;
        LogoutCommand = new RelayCommand(_ => Logout());

        ShowLogin();
    }

    public BaseViewModel? CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        set => SetProperty(ref _isAuthenticated, value);
    }

    public User? CurrentUser => _authService.CurrentUser;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public ICommand NavigateDashboardCommand { get; }
    public ICommand NavigateOrdersCommand { get; }
    public ICommand NavigateDishesCommand { get; }
    public ICommand NavigateTablesCommand { get; }
    public ICommand NavigateCustomersCommand { get; }
    public ICommand NavigateAdminCommand { get; }
    public ICommand LogoutCommand { get; }

    public void ShowLogin()
    {
        IsAuthenticated = false;
        OnPropertyChanged(nameof(CurrentUser));
        OnPropertyChanged(nameof(IsAdmin));
        _navigateAdminCommand.RaiseCanExecuteChanged();
        CurrentViewModel = new LoginViewModel(_authService, ShowRegister, LoginCompleted);
    }

    private void ShowRegister()
    {
        CurrentViewModel = new RegisterViewModel(_authService, ShowLogin);
    }

    private async void LoginCompleted()
    {
        IsAuthenticated = true;
        OnPropertyChanged(nameof(CurrentUser));
        OnPropertyChanged(nameof(IsAdmin));
        _navigateAdminCommand.RaiseCanExecuteChanged();
        await ShowDashboardAsync();
    }

    private void Logout()
    {
        _authService.Logout();
        ShowLogin();
    }

    private async Task ShowDashboardAsync()
    {
        var vm = new DashboardViewModel(_context);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private async Task ShowOrdersAsync()
    {
        var vm = new OrdersViewModel(_context, _authService);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private async Task ShowDishesAsync()
    {
        var vm = new DishesViewModel(_context);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private async Task ShowTablesAsync()
    {
        var vm = new TablesViewModel(_context);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private async Task ShowCustomersAsync()
    {
        var vm = new CustomersViewModel(_context);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }

    private async Task ShowAdminAsync()
    {
        var vm = new AdminViewModel(_context);
        await vm.LoadAsync();
        CurrentViewModel = vm;
    }
}
