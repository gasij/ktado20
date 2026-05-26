using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using Ktadoj.Web.Models;

namespace Ktadoj.Web.Services;

public sealed class UserStore
{
    private readonly ConcurrentDictionary<string, UserAccount> _users = new(StringComparer.OrdinalIgnoreCase);

    public bool Register(string userName, string password, out string? error)
    {
        error = null;
        userName = userName.Trim();
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            error = "Имя пользователя и пароль обязательны.";
            return false;
        }

        if (!_users.TryAdd(userName, new UserAccount
        {
            UserName = userName,
            PasswordHash = HashPassword(password)
        }))
        {
            error = "Пользователь уже существует.";
            return false;
        }

        return true;
    }

    public bool Validate(string userName, string password)
    {
        if (!_users.TryGetValue(userName.Trim(), out var account))
            return false;

        return account.PasswordHash == HashPassword(password);
    }

    public bool Exists(string userName) => _users.ContainsKey(userName.Trim());

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
