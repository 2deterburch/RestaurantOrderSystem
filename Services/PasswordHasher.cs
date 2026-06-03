using System.Security.Cryptography;
using System.Text;

namespace RestaurantOrderSystem.Services;

public static class PasswordHasher
{
    // Для курсової роботи SHA256 достатньо простий для пояснення.
    // У production краще використовувати BCrypt/Argon2 із salt.
    public static string Hash(string password)
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = SHA256.HashData(bytes);
        return Convert.ToHexString(hashBytes);
    }

    public static bool Verify(string password, string hash)
    {
        return Hash(password).Equals(hash, StringComparison.OrdinalIgnoreCase);
    }
}
