using Library.Api.Security;
using Library.Api.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users").WithTags("Users");

        group.MapGet("/", async (LibraryDbContext db, CancellationToken ct) =>
        {
            var users = await db.Users
                .AsNoTracking()
                .OrderBy(u => u.Name)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role,
                    Phone = u.Phone,
                    Address = u.Address,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync(ct);

            return Results.Ok(users);
        })
        .WithName("GetUsers");

        group.MapGet("/{userId:guid}", async (Guid userId, LibraryDbContext db, CancellationToken ct) =>
        {
            var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
            return user is null ? Results.NotFound() : Results.Ok(UserMappings.ToDto(user));
        })
        .WithName("GetUserById");

        group.MapPut("/{userId:guid}/profile", async (
            Guid userId,
            UpdateProfileRequest request,
            LibraryDbContext db,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var callerId = UserHeader.GetUserId(httpContext);
            if (callerId is null)
            {
                return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            if (callerId.Value != userId)
            {
                return Results.Json(new { error = "Bạn chỉ có thể cập nhật hồ sơ của chính mình." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
            if (user is null || !user.IsActive)
            {
                return Results.NotFound(new { error = "Không tìm thấy tài khoản." });
            }

            var name = (request.Name ?? string.Empty).Trim();
            var phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
            var address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();

            if (name.Length < 2 || name.Length > 200)
            {
                return Results.BadRequest(new { error = "Họ tên phải từ 2 đến 200 ký tự." });
            }

            if (phone is { Length: > 30 })
            {
                return Results.BadRequest(new { error = "Số điện thoại tối đa 30 ký tự." });
            }

            if (address is { Length: > 500 })
            {
                return Results.BadRequest(new { error = "Địa chỉ tối đa 500 ký tự." });
            }

            user.Name = name;
            user.Phone = phone;
            user.Address = address;
            user.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);

            return Results.Ok(UserMappings.ToDto(user));
        })
        .WithName("UpdateUserProfile")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapGet("/{userId:guid}/reservations", async (Guid userId, string? status, LibraryDbContext db, CancellationToken ct) =>
        {
            if (!await db.Users.AnyAsync(u => u.Id == userId, ct))
            {
                return Results.NotFound();
            }

            var query = db.Reservations.AsNoTracking().Where(r => r.UserId == userId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<ReservationStatus>(status, ignoreCase: true, out var parsedStatus))
                {
                    return Results.BadRequest(new { error = "Trạng thái không hợp lệ." });
                }

                query = query.Where(r => r.Status == parsedStatus);
            }

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    BookId = r.BookId,
                    BookTitle = r.Book.Title,
                    BranchId = r.BranchId,
                    BranchName = r.Branch != null ? r.Branch.Name : null,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ProcessedAt = r.ProcessedAt,
                    BorrowedAt = r.BorrowedAt,
                    DueDate = r.DueDate,
                    ReturnedAt = r.ReturnedAt,
                    RejectReason = r.RejectReason,
                    RenewCount = r.RenewCount,
                    RenewedAt = r.RenewedAt
                })
                .ToListAsync(ct);

            await ReservationsEndpoints.PopulateWaitlistPositionsAsync(db, items, ct);
            return Results.Ok(items);
        })
        .WithName("GetUserReservations");

        return app;
    }
}
