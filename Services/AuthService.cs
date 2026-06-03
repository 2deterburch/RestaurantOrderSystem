using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Data;
using RestaurantOrderSystem.Models;

namespace RestaurantOrderSystem.Services;

public class AuthService
{
    private readonly RestaurantDbContext _context;

    public AuthService(RestaurantDbContext context)
    {
        _context = context;
    }

    public User? CurrentUser { get; private set; }

    public async Task<(bool Success, string Message, User? User)> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Введіть логін і пароль.", null);
        }

        var normalizedUsername = username.Trim();
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == normalizedUsername);
        if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return (false, "Неправильний логін або пароль.", null);
        }

        CurrentUser = user;
        return (true, $"Вітаємо, {user.FullName}!", user);
    }

    public async Task<(bool Success, string Message)> RegisterAsync(string fullName, string username, string password, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return (false, "Заповніть усі поля.");
        }

        if (password.Length < 6)
        {
            return (false, "Пароль має містити мінімум 6 символів.");
        }

        var normalizedUsername = username.Trim();
        var exists = await _context.Users.AnyAsync(x => x.Username == normalizedUsername);
        if (exists)
        {
            return (false, "Користувач із таким логіном вже існує.");
        }

        var user = new User
        {
            FullName = fullName.Trim(),
            Username = normalizedUsername,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return (true, "Реєстрація успішна. Тепер увійдіть у систему.");
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
