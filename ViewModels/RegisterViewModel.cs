using System.Windows;
using System.Windows.Input;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Models;
using RestaurantOrderSystem.Services;

namespace RestaurantOrderSystem.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _authService;
    private readonly Action _backToLogin;
    private string _fullName = string.Empty;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private UserRole _selectedRole = UserRole.Waiter;
    private string _message = string.Empty;

    public RegisterViewModel(AuthService authService, Action backToLogin)
    {
        _authService = authService;
        _backToLogin = backToLogin;
        RegisterCommand = new AsyncRelayCommand(RegisterAsync);
        BackCommand = new RelayCommand(_ => _backToLogin());
    }

    public IEnumerable<UserRole> Roles { get; } = Enum.GetValues<UserRole>();

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public UserRole SelectedRole
    {
        get => _selectedRole;
        set => SetProperty(ref _selectedRole, value);
    }

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand RegisterCommand { get; }
    public ICommand BackCommand { get; }

    private async Task RegisterAsync(object? _)
    {
        var result = await _authService.RegisterAsync(FullName, Username, Password, SelectedRole);
        Message = result.Message;
        MessageBox.Show(result.Message, "Реєстрація", MessageBoxButton.OK, result.Success ? MessageBoxImage.Information : MessageBoxImage.Warning);

        if (result.Success)
        {
            _backToLogin();
        }
    }
}
