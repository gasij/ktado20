namespace Ktadoj.Web.Models;

public sealed class RegisterRequest
{
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class LoginRequest
{
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
}

public sealed class JwtLoginResponse
{
    public string Token { get; set; } = "";
    public string UserName { get; set; } = "";
}

public sealed class CookieLoginResponse
{
    public string Message { get; set; } = "";
    public string Token { get; set; } = "";
    public string UserName { get; set; } = "";
}
