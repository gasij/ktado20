using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ktadoj.Web.Models;
using Ktadoj.Web.Services;

namespace Ktadoj.Web.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    UserStore userStore,
    JwtTokenService jwtTokenService) : ControllerBase
{
    [HttpPost("register")]
    [IgnoreAntiforgeryToken]
    [AllowAnonymous]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (!userStore.Register(request.UserName, request.Password, out var error))
            return BadRequest(new { error });

        return Ok(new { message = "Регистрация успешна." });
    }

    [HttpPost("login-cookie")]
    [IgnoreAntiforgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> LoginCookie([FromBody] LoginRequest request)
    {
        if (!userStore.Validate(request.UserName, request.Password))
            return Unauthorized(new { error = "Неверное имя пользователя или пароль." });

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, request.UserName.Trim())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });

        var userName = request.UserName.Trim();
        var token = jwtTokenService.GenerateToken(userName);

        return Ok(new CookieLoginResponse
        {
            Message = "Вход выполнен (cookie + JWT для чата).",
            Token = token,
            UserName = userName
        });
    }

    [HttpPost("login-jwt")]
    [IgnoreAntiforgeryToken]
    [AllowAnonymous]
    public IActionResult LoginJwt([FromBody] LoginRequest request)
    {
        if (!userStore.Validate(request.UserName, request.Password))
            return Unauthorized(new { error = "Неверное имя пользователя или пароль." });

        var token = jwtTokenService.GenerateToken(request.UserName.Trim());
        return Ok(new JwtLoginResponse { Token = token, UserName = request.UserName.Trim() });
    }

    [HttpPost("logout-cookie")]
    [IgnoreAntiforgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public async Task<IActionResult> LogoutCookie()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Выход выполнен." });
    }
}
