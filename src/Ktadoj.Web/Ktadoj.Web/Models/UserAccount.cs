namespace Ktadoj.Web.Models;

public sealed class UserAccount
{
    public required string UserName { get; init; }
    public required string PasswordHash { get; init; }
}
