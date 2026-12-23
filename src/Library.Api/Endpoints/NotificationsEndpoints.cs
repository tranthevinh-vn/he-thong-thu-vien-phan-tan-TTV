using Library.Api.Security;
using Library.Contracts.Dtos;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class NotificationsEndpoints
{
    public static IEndpointRouteBuilder MapNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/notifications").WithTags("Notifications");

        group.MapGet("/", async (bool? unreadOnly, int? take, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
            {
                return Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var limit = Math.Clamp(take ?? 50, 1, 200);
            var query = db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
            if (unreadOnly == true)
            {
                query = query.Where(n => !n.IsRead);
            }

            var items = (await query.OrderByDescending(n => n.CreatedAt).Take(limit).ToListAsync(ct)).Select(ToDto).ToList();
            return Results.Ok(items);
        })
        .WithName("GetNotifications");

        group.MapGet("/unread-count", async (LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
            {
                return Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var count = await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, ct);
            return Results.Ok(new { count });
        })
        .WithName("GetUnreadNotificationCount");

        group.MapGet("/recent", async (int? take, LibraryDbContext db, CancellationToken ct) =>
        {
            var limit = Math.Clamp(take ?? 50, 1, 100);
            var items = (await db.Notifications.AsNoTracking()
                .OrderByDescending(n => n.CreatedAt)
                .Take(limit)
                .ToListAsync(ct)).Select(ToDto).ToList();
            return Results.Ok(items);
        })
        .WithName("GetRecentNotifications");

        group.MapPost("/{id:guid}/read", async (Guid id, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
            {
                return Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, ct);
            if (notification is null)
            {
                return Results.NotFound();
            }

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await db.SaveChangesAsync(ct);
            }

            return Results.Ok(ToDto(notification));
        })
        .WithName("MarkNotificationRead")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/read-all", async (LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
            {
                return Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var now = DateTime.UtcNow;
            await db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true).SetProperty(n => n.ReadAt, now), ct);
            return Results.Ok(new { count = 0 });
        })
        .WithName("MarkAllNotificationsRead")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    private static NotificationDto ToDto(Library.Data.Entities.Notification n) => new()
    {
        Id = n.Id,
        UserId = n.UserId,
        Title = n.Title,
        Message = n.Message,
        Type = n.Type,
        ReservationId = n.ReservationId,
        IsRead = n.IsRead,
        CreatedAt = n.CreatedAt,
        ReadAt = n.ReadAt
    };
}
