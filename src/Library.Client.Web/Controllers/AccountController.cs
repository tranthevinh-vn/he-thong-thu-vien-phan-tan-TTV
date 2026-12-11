using System.Security.Claims;
using Library.Client.Web.Extensions;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

public class AccountController : Controller
{
    private readonly LibraryApiClient _api;

    public AccountController(LibraryApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl, CancellationToken ct = default)
    {
        var users = await LoadUsersAsync(ct);
        ViewData["ReturnUrl"] = returnUrl;
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(Guid userId, string? returnUrl, CancellationToken ct = default)
    {
        var users = await LoadUsersAsync(ct);
        var user = users.FirstOrDefault(u => u.Id == userId);
        if (user is null)
        {
            TempData["Error"] = "Không tìm thấy tài khoản đã chọn. Vui lòng thử lại.";
            return RedirectToAction(nameof(Login), new { returnUrl });
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, string.IsNullOrWhiteSpace(user.Role) ? "Reader" : user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = true });

        TempData["Message"] = $"Xin chào {user.Name}.";
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Message"] = "Bạn đã đăng xuất.";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Denied() => View();

    private async Task<List<UserDto>> LoadUsersAsync(CancellationToken ct)
    {
        try
        {
            return await _api.GetUsersAsync(ct) ?? new List<UserDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không kết nối được Library API. Vui lòng kiểm tra dịch vụ và thử lại.";
            return new List<UserDto>();
        }
    }
}
