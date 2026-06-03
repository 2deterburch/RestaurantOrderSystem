using System.Windows;
using System.Windows.Input;
using RestaurantOrderSystem.Commands;
using RestaurantOrderSystem.Services;

namespace RestaurantOrderSystem.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _authService;
    private readonly Action _openRegister;
    private readonly Action _loginCompleted;
    private string _username = "admin";
    private string _password = "admin123";
    private string _message = string.Empty;

    public LoginViewModel(AuthService authService, Action openRegister, Action loginCompleted)
    {
        _authService = authService;
        _openRegister = openRegister;
        _loginCompleted = loginCompleted;
        LoginCommand = new AsyncRelayCommand(LoginAsync);
        OpenRegisterCommand = new RelayCommand(_ => _openRegister());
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

    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public ICommand LoginCommand { get; }
    public ICommand OpenRegisterCommand { get; }

    private async Task LoginAsync(object? _)
    {
        var result = await _authService.LoginAsync(Username, Password);
        Message = result.Message;

        if (result.Success)
        {
            MessageBox.Show(result.Message, "Авторизація", MessageBoxButton.OK, MessageBoxImage.Information);
            _loginCompleted();
        }
    }
}
