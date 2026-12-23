using System.Security.Claims;
using Library.Client.Web.Extensions;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Options;
using Library.Contracts.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Library.Client.Web.Controllers;

public class AccountController : Controller
{
    private readonly LibraryApiClient _api;
    private readonly IClientRateLimiter _rateLimiter;
    private readonly RateLimitOptions _rateLimitOptions;

    public AccountController(
        LibraryApiClient api,
        IClientRateLimiter rateLimiter,
        IOptions<RateLimitOptions> rateLimitOptions)
    {
        _api = api;
        _rateLimiter = rateLimiter;
        _rateLimitOptions = rateLimitOptions.Value;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var ip = GetClientIp();

        if (!await _rateLimiter.IsAllowedAsync("client:login:ip", ip, _rateLimitOptions.LoginPerIpPerMinute, TimeSpan.FromMinutes(1))
            || !await _rateLimiter.IsAllowedAsync("client:login:email", email, _rateLimitOptions.LoginPerMinute, TimeSpan.FromMinutes(1)))
        {
            Response.StatusCode = StatusCodes.Status429TooManyRequests;
            ModelState.AddModelError(string.Empty, "Bạn đã thử đăng nhập quá nhiều lần. Vui lòng thử lại sau ít phút.");
            return View(model);
        }

        var result = await _api.LoginAsync(email, model.Password, ct);
        if (!result.Success || result.User is null)
        {
            Response.StatusCode = (int)result.StatusCode;
            var error = result.StatusCode == System.Net.HttpStatusCode.Unauthorized
                ? "Email hoặc mật khẩu không đúng."
                : result.Error ?? "Không thể đăng nhập. Vui lòng thử lại.";
            ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        await SignInUserAsync(result.User, model.RememberMe);
        TempData["Message"] = $"Xin chào {result.User.Name}.";
        return Url.IsLocalUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl!) : RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var passwordError = PasswordPolicy.Validate(model.Password);
        if (passwordError is not null)
        {
            ModelState.AddModelError(nameof(model.Password), passwordError);
            return View(model);
        }

        var ip = GetClientIp();
        if (!await _rateLimiter.IsAllowedAsync("client:register:ip", ip, _rateLimitOptions.RegisterPerHour, TimeSpan.FromHours(1)))
        {
            Response.StatusCode = StatusCodes.Status429TooManyRequests;
            ModelState.AddModelError(string.Empty, "Bạn đã đăng ký quá nhiều tài khoản. Vui lòng thử lại sau.");
            return View(model);
        }

        var result = await _api.RegisterAsync(new RegisterRequest
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = model.Phone,
            Address = model.Address,
            Password = model.Password
        }, ct);

        if (!result.Success || result.User is null)
        {
            Response.StatusCode = (int)result.StatusCode;
            ModelState.AddModelError(string.Empty, result.Error ?? "Không tạo được tài khoản. Vui lòng thử lại.");
            return View(model);
        }

        await SignInUserAsync(result.User, persistent: false);
        TempData["Message"] = "Đăng ký thành công. Chào mừng bạn đến với thư viện.";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Message"] = "Bạn đã đăng xuất.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Challenge();
        }

        var user = await TryLoadUserAsync(userId.Value, ct);
        if (user is null)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(ToProfileViewModel(user));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel model, CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Challenge();
        }

        var name = (model.Name ?? string.Empty).Trim();
        if (name.Length is < 2 or > 200)
        {
            ModelState.AddModelError(nameof(model.Name), "Họ tên phải từ 2 đến 200 ký tự.");
        }

        if (model.Phone is { Length: > 30 })
        {
            ModelState.AddModelError(nameof(model.Phone), "Số điện thoại tối đa 30 ký tự.");
        }

        if (model.Address is { Length: > 500 })
        {
            ModelState.AddModelError(nameof(model.Address), "Địa chỉ tối đa 500 ký tự.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateUserAsync(model, userId.Value, ct);
            return View("Profile", model);
        }

        var result = await _api.UpdateProfileAsync(userId.Value, new UpdateProfileRequest
        {
            Name = name,
            Phone = model.Phone,
            Address = model.Address
        }, ct);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không cập nhật được hồ sơ. Vui lòng thử lại.");
            await PopulateUserAsync(model, userId.Value, ct);
            return View("Profile", model);
        }

        var auth = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await SignInUserAsync(result.User, auth.Properties?.IsPersistent ?? false);
        TempData["Message"] = "Đã cập nhật hồ sơ.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ProfileViewModel model, CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Challenge();
        }

        if (string.IsNullOrWhiteSpace(model.CurrentPassword))
        {
            ModelState.AddModelError(string.Empty, "Vui lòng nhập mật khẩu hiện tại.");
        }

        var passwordError = PasswordPolicy.Validate(model.NewPassword);
        if (passwordError is not null)
        {
            ModelState.AddModelError(string.Empty, passwordError);
        }
        else if (model.NewPassword != model.ConfirmPassword)
        {
            ModelState.AddModelError(string.Empty, "Mật khẩu mới nhập lại không khớp.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateUserAsync(model, userId.Value, ct);
            return View("Profile", model);
        }

        var result = await _api.ChangePasswordAsync(userId.Value, new ChangePasswordRequest
        {
            CurrentPassword = model.CurrentPassword!,
            NewPassword = model.NewPassword!
        }, ct);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Không đổi được mật khẩu. Vui lòng thử lại.");
            await PopulateUserAsync(model, userId.Value, ct);
            return View("Profile", model);
        }

        TempData["Message"] = "Đã đổi mật khẩu.";
        return RedirectToAction(nameof(Profile));
    }

    public IActionResult Denied() => View();

    private async Task<UserDto?> TryLoadUserAsync(Guid userId, CancellationToken ct)
    {
        try
        {
            var user = await _api.GetUserAsync(userId, ct);
            if (user is null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                TempData["Error"] = "Không tìm thấy tài khoản. Vui lòng đăng nhập lại.";
            }

            return user;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được hồ sơ từ Library API. Vui lòng thử lại sau.";
            return null;
        }
    }

    private async Task PopulateUserAsync(ProfileViewModel model, Guid userId, CancellationToken ct)
    {
        var user = await TryLoadUserAsync(userId, ct);
        if (user is not null)
        {
            model.User = user;
        }
    }

    private static ProfileViewModel ToProfileViewModel(UserDto user) => new()
    {
        User = user,
        Name = user.Name,
        Phone = user.Phone,
        Address = user.Address
    };

    private async Task SignInUserAsync(UserDto user, bool persistent)
    {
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
            new AuthenticationProperties { IsPersistent = persistent });
    }

    private string GetClientIp()
    {
        var forwarded = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(forwarded))
        {
            return forwarded.Split(',')[0].Trim();
        }

        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
