using Library.Api.Security;
using Library.Api.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Options;
using Library.Contracts.Security;
using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Library.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Auth")
            .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/login", async (
            LoginRequest request,
            LibraryDbContext db,
            UserPasswordService passwords,
            IRateLimiter rateLimiter,
            IOptions<RateLimitOptions> rateLimitOptions,
            HttpContext httpContext,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var email = UserHeader.NormalizeEmail(request.Email);
            var ip = UserHeader.GetClientIp(httpContext);
            var options = rateLimitOptions.Value;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { error = "Vui lòng nhập email và mật khẩu." });
            }

            if (!await rateLimiter.IsAllowedAsync("login:email", email, options.LoginPerMinute, TimeSpan.FromMinutes(1), ct)
                || !await rateLimiter.IsAllowedAsync("login:ip", ip, options.LoginPerIpPerMinute, TimeSpan.FromMinutes(1), ct))
            {
                return Results.Json(
                    new { error = "Bạn đã thử đăng nhập quá nhiều lần. Vui lòng thử lại sau ít phút." },
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            var user = await db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email, ct);
            if (user is null || !user.IsActive || !passwords.Verify(user, request.Password))
            {
                if (user is null)
                {
                    passwords.Verify(new User { PasswordHash = SeedData.DemoPasswordHash }, request.Password);
                }

                loggerFactory.CreateLogger("Auth").LogInformation("Đăng nhập thất bại cho email {Email}.", email);
                return Results.Json(
                    new { error = "Email hoặc mật khẩu không đúng." },
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            return Results.Ok(UserMappings.ToDto(user));
        })
        .WithName("Login");

        group.MapPost("/register", async (
            RegisterRequest request,
            LibraryDbContext db,
            UserPasswordService passwords,
            IRateLimiter rateLimiter,
            IOptions<RateLimitOptions> rateLimitOptions,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var name = (request.Name ?? string.Empty).Trim();
            var email = UserHeader.NormalizeEmail(request.Email);
            var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
            var address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
            var options = rateLimitOptions.Value;

            if (name.Length < 2 || name.Length > 200)
            {
                return Results.BadRequest(new { error = "Họ tên phải từ 2 đến 200 ký tự." });
            }

            if (!UserHeader.IsValidEmail(email))
            {
                return Results.BadRequest(new { error = "Email không hợp lệ." });
            }

            if (phone is { Length: > 30 })
            {
                return Results.BadRequest(new { error = "Số điện thoại tối đa 30 ký tự." });
            }

            if (address is { Length: > 500 })
            {
                return Results.BadRequest(new { error = "Địa chỉ tối đa 500 ký tự." });
            }

            var passwordError = PasswordPolicy.Validate(request.Password);
            if (passwordError is not null)
            {
                return Results.BadRequest(new { error = passwordError });
            }

            var ip = UserHeader.GetClientIp(httpContext);
            if (!await rateLimiter.IsAllowedAsync("register:ip", ip, options.RegisterPerHour, TimeSpan.FromHours(1), ct))
            {
                return Results.Json(
                    new { error = "Bạn đã đăng ký quá nhiều tài khoản. Vui lòng thử lại sau." },
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            if (await db.Users.AnyAsync(u => u.Email.ToLower() == email, ct))
            {
                return Results.Conflict(new { error = "Email này đã được sử dụng." });
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                Role = "Reader",
                IsActive = true,
                Phone = phone,
                Address = address,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = passwords.Hash(user, request.Password);

            db.Users.Add(user);
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                return Results.Conflict(new { error = "Email này đã được sử dụng." });
            }

            return Results.Created($"/users/{user.Id}", UserMappings.ToDto(user));
        })
        .WithName("Register");

        group.MapPost("/change-password", async (
            ChangePasswordRequest request,
            LibraryDbContext db,
            UserPasswordService passwords,
            IRateLimiter rateLimiter,
            IOptions<RateLimitOptions> rateLimitOptions,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userId = UserHeader.GetUserId(httpContext);
            if (userId is null)
            {
                return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var options = rateLimitOptions.Value;
            if (!await rateLimiter.IsAllowedAsync("change-password:user", userId.Value.ToString(), options.ChangePasswordPerMinute, TimeSpan.FromMinutes(1), ct))
            {
                return Results.Json(
                    new { error = "Bạn đã thử đổi mật khẩu quá nhiều lần. Vui lòng thử lại sau ít phút." },
                    statusCode: StatusCodes.Status429TooManyRequests);
            }

            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return Results.BadRequest(new { error = "Vui lòng nhập mật khẩu hiện tại." });
            }

            var newPasswordError = PasswordPolicy.Validate(request.NewPassword);
            if (newPasswordError is not null)
            {
                return Results.BadRequest(new { error = newPasswordError });
            }

            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId.Value, ct);
            if (user is null || !user.IsActive)
            {
                return Results.NotFound(new { error = "Không tìm thấy tài khoản." });
            }

            if (!passwords.Verify(user, request.CurrentPassword))
            {
                return Results.BadRequest(new { error = "Mật khẩu hiện tại không đúng." });
            }

            if (request.CurrentPassword == request.NewPassword)
            {
                return Results.BadRequest(new { error = "Mật khẩu mới phải khác mật khẩu hiện tại." });
            }

            user.PasswordHash = passwords.Hash(user, request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);

            return Results.NoContent();
        })
        .WithName("ChangePassword");

        return app;
    }
}
