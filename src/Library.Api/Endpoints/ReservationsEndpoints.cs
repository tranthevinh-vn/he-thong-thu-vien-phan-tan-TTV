using System.Text.Json;
using Library.Api.Security;
using Library.Contracts.Domain;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Contracts.Events;
using Library.Contracts.Messaging;
using Library.Contracts.Options;
using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Library.Api.Endpoints;

public static class ReservationsEndpoints
{
    public static IEndpointRouteBuilder MapReservationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reservations").WithTags("Reservations");

        group.MapPost("/", async (CreateReservationRequest request, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            if (!await db.Users.AnyAsync(u => u.Id == request.UserId, ct))
            {
                return Results.BadRequest(new { error = "Người dùng không tồn tại." });
            }

            var bookTitle = await db.Books
                .Where(b => b.Id == request.BookId)
                .Select(b => b.Title)
                .FirstOrDefaultAsync(ct);

            if (bookTitle is null)
            {
                return Results.BadRequest(new { error = "Sách không tồn tại." });
            }

            const string duplicateError = "Bạn đã có đơn đặt mượn đang hoạt động cho cuốn sách này.";
            var hasActiveReservation = await db.Reservations.AnyAsync(
                r => r.UserId == request.UserId
                    && r.BookId == request.BookId
                    && (r.Status == ReservationStatus.Pending
                        || r.Status == ReservationStatus.Reserved
                        || r.Status == ReservationStatus.Borrowed),
                ct);

            if (hasActiveReservation)
            {
                return Results.Conflict(new { error = duplicateError });
            }

            var correlationId = ResolveCorrelationId(http);
            var now = DateTime.UtcNow;

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                BookId = request.BookId,
                Status = ReservationStatus.Pending,
                CreatedAt = now,
                CorrelationId = correlationId
            };

            var evt = new ReservationRequested
            {
                MessageId = Guid.NewGuid(),
                ReservationId = reservation.Id,
                UserId = request.UserId,
                BookId = request.BookId,
                CorrelationId = correlationId,
                OccurredAt = now
            };

            var outbox = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = RoutingKeys.ReservationRequested,
                Payload = JsonSerializer.Serialize(evt, MessagingJson.Options),
                OccurredAt = now,
                CorrelationId = correlationId
            };

            await using var tx = await db.Database.BeginTransactionAsync(ct);
            db.Reservations.Add(reservation);
            db.OutboxMessages.Add(outbox);

            try
            {
                await db.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                return Results.Conflict(new { error = duplicateError });
            }

            var body = new ReservationDto
            {
                Id = reservation.Id,
                UserId = reservation.UserId,
                BookId = reservation.BookId,
                BookTitle = bookTitle,
                Status = reservation.Status,
                CreatedAt = reservation.CreatedAt
            };

            return Results.Accepted($"/reservations/{reservation.Id}", body);
        })
        .WithName("CreateReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapGet("/", async (string? status, int? take, LibraryDbContext db, CancellationToken ct) =>
        {
            var limit = Math.Clamp(take ?? 100, 1, 200);
            var query = db.Reservations.AsNoTracking();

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
                .Take(limit)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    BookId = r.BookId,
                    BookTitle = r.Book.Title,
                    UserName = r.User.Name,
                    UserEmail = r.User.Email,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ProcessedAt = r.ProcessedAt,
                    BorrowedAt = r.BorrowedAt,
                    DueDate = r.DueDate,
                    ReturnedAt = r.ReturnedAt,
                    RejectReason = r.RejectReason
                })
                .ToListAsync(ct);

            return Results.Ok(items);
        })
        .WithName("GetAllReservations");

        group.MapGet("/{id:guid}", async (Guid id, LibraryDbContext db, CancellationToken ct) =>
        {
            var dto = await db.Reservations
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    BookId = r.BookId,
                    BookTitle = r.Book.Title,
                    UserName = r.User.Name,
                    UserEmail = r.User.Email,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ProcessedAt = r.ProcessedAt,
                    BorrowedAt = r.BorrowedAt,
                    DueDate = r.DueDate,
                    ReturnedAt = r.ReturnedAt,
                    RejectReason = r.RejectReason
                })
                .FirstOrDefaultAsync(ct);

            return dto is null ? Results.NotFound() : Results.Ok(dto);
        })
        .WithName("GetReservationById");

        group.MapGet("/recent", async (int? take, LibraryDbContext db, CancellationToken ct) =>
        {
            var limit = Math.Clamp(take ?? 20, 1, 50);

            var items = await db.Reservations
                .AsNoTracking()
                .OrderByDescending(r => r.ProcessedAt ?? r.CreatedAt)
                .Take(limit)
                .Select(r => new ReservationDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    BookId = r.BookId,
                    BookTitle = r.Book.Title,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    ProcessedAt = r.ProcessedAt,
                    BorrowedAt = r.BorrowedAt,
                    DueDate = r.DueDate,
                    ReturnedAt = r.ReturnedAt,
                    RejectReason = r.RejectReason
                })
                .ToListAsync(ct);

            return Results.Ok(items);
        })
        .WithName("GetRecentReservations");

        group.MapGet("/{id:guid}/audit", async (Guid id, LibraryDbContext db, CancellationToken ct) =>
        {
            if (!await db.Reservations.AnyAsync(r => r.Id == id, ct))
            {
                return Results.NotFound();
            }

            var logs = await db.AuditLogs
                .AsNoTracking()
                .Where(a => a.ReservationId == id)
                .OrderBy(a => a.Timestamp)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    ReservationId = a.ReservationId,
                    Event = a.Event,
                    Status = a.Status,
                    Timestamp = a.Timestamp,
                    CorrelationId = a.CorrelationId
                })
                .ToListAsync(ct);

            return Results.Ok(logs);
        })
        .WithName("GetReservationAudit");

        group.MapPost("/{id:guid}/cancel", async (Guid id, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var header = http.Request.Headers["X-User-Id"].FirstOrDefault();
            if (!Guid.TryParse(header, out var requesterId))
            {
                return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.BookCopy)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (reservation is null)
            {
                return Results.NotFound();
            }

            if (reservation.UserId != requesterId)
            {
                return Results.Json(new { error = "Bạn chỉ có thể hủy đơn của mình." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (!ReservationStateMachine.CanCancel(reservation.Status))
            {
                return Results.Conflict(new { error = "Chỉ có thể hủy đơn đang chờ xử lý hoặc đang giữ sách." });
            }

            var correlationId = ResolveCorrelationId(http);
            var now = DateTime.UtcNow;
            var oldStatus = reservation.Status;

            reservation.Status = ReservationStatus.Cancelled;
            reservation.RejectReason = "Người đọc hủy đơn";
            reservation.ProcessedAt = now;

            if (reservation.BookCopy is { Status: BookCopyStatus.Reserved })
            {
                reservation.BookCopy.Status = BookCopyStatus.Available;
            }

            AddAuditLog(db, reservation, "reservation.cancelled", correlationId);
            AddStatusChangedEvent(db, reservation, oldStatus, now, correlationId);

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Conflict(new { error = "Đơn đã được thay đổi bởi thao tác khác, vui lòng tải lại." });
            }

            return Results.Ok(ToDto(reservation));
        })
        .WithName("CancelReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/borrow", async (Guid id, LibraryDbContext db, HttpContext http, IOptions<ReservationOptions> options, CancellationToken ct) =>
        {
            var authError = await RequireLibrarianAsync(http, db, ct);
            if (authError is not null)
            {
                return authError;
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.BookCopy)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (reservation is null)
            {
                return Results.NotFound();
            }

            if (!ReservationStateMachine.CanBorrow(reservation.Status))
            {
                return Results.Conflict(new { error = "Chỉ có thể mượn khi đơn ở trạng thái Reserved." });
            }

            if (reservation.BookCopy is null)
            {
                return Results.Conflict(new { error = "Đơn chưa được gán bản sách." });
            }

            if (reservation.BookCopy.Status != BookCopyStatus.Reserved)
            {
                return Results.Conflict(new { error = "Bản sách không còn ở trạng thái được giữ." });
            }

            var correlationId = ResolveCorrelationId(http);
            var now = DateTime.UtcNow;
            var oldStatus = reservation.Status;
            var loanDays = Math.Max(1, options.Value.LoanDays);

            reservation.Status = ReservationStatus.Borrowed;
            reservation.BorrowedAt = now;
            reservation.DueDate = now.AddDays(loanDays);
            reservation.ReturnedAt = null;
            reservation.BookCopy.Status = BookCopyStatus.Borrowed;

            AddAuditLog(db, reservation, "reservation.borrowed", correlationId);
            AddStatusChangedEvent(db, reservation, oldStatus, now, correlationId);

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Conflict(new { error = "Đơn đã được thay đổi bởi thao tác khác, vui lòng tải lại." });
            }

            return Results.Ok(ToDto(reservation));
        })
        .WithName("BorrowReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/return", async (Guid id, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var authError = await RequireLibrarianAsync(http, db, ct);
            if (authError is not null)
            {
                return authError;
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.BookCopy)
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (reservation is null)
            {
                return Results.NotFound();
            }

            if (!ReservationStateMachine.CanReturn(reservation.Status))
            {
                return Results.Conflict(new { error = "Chỉ có thể trả khi đơn ở trạng thái Borrowed." });
            }

            if (reservation.BookCopy is null)
            {
                return Results.Conflict(new { error = "Đơn chưa được gán bản sách." });
            }

            if (reservation.BookCopy.Status != BookCopyStatus.Borrowed)
            {
                return Results.Conflict(new { error = "Bản sách không ở trạng thái đang mượn." });
            }

            var correlationId = ResolveCorrelationId(http);
            var now = DateTime.UtcNow;
            var oldStatus = reservation.Status;

            reservation.Status = ReservationStatus.Returned;
            reservation.ReturnedAt = now;
            reservation.BookCopy.Status = BookCopyStatus.Available;

            AddAuditLog(db, reservation, "reservation.returned", correlationId);
            AddStatusChangedEvent(db, reservation, oldStatus, now, correlationId);

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Conflict(new { error = "Đơn đã được thay đổi bởi thao tác khác, vui lòng tải lại." });
            }

            return Results.Ok(ToDto(reservation));
        })
        .WithName("ReturnReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    private static ReservationDto ToDto(Reservation reservation) => new()
    {
        Id = reservation.Id,
        UserId = reservation.UserId,
        BookId = reservation.BookId,
        BookTitle = reservation.Book?.Title ?? string.Empty,
        Status = reservation.Status,
        CreatedAt = reservation.CreatedAt,
        ProcessedAt = reservation.ProcessedAt,
        BorrowedAt = reservation.BorrowedAt,
        DueDate = reservation.DueDate,
        ReturnedAt = reservation.ReturnedAt,
        RejectReason = reservation.RejectReason
    };

    private static async Task<IResult?> RequireLibrarianAsync(HttpContext http, LibraryDbContext db, CancellationToken ct)
    {
        if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
        {
            return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
        }

        var isLibrarian = await db.Users.AnyAsync(
            u => u.Id == userId && u.Role == "Librarian",
            ct);

        return isLibrarian
            ? null
            : Results.Json(new { error = "Chỉ thủ thư mới được thực hiện thao tác này." }, statusCode: StatusCodes.Status403Forbidden);
    }

    private static void AddStatusChangedEvent(
        LibraryDbContext db,
        Reservation reservation,
        ReservationStatus oldStatus,
        DateTime now,
        string correlationId)
    {
        var evt = new ReservationStatusChanged
        {
            MessageId = Guid.NewGuid(),
            ReservationId = reservation.Id,
            OldStatus = oldStatus.ToString(),
            NewStatus = reservation.Status.ToString(),
            Reason = reservation.RejectReason,
            CorrelationId = correlationId,
            OccurredAt = now
        };

        db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = RoutingKeys.ReservationStatusChanged,
            Payload = JsonSerializer.Serialize(evt, MessagingJson.Options),
            OccurredAt = now,
            CorrelationId = correlationId
        });
    }

    private static void AddAuditLog(LibraryDbContext db, Reservation reservation, string eventName, string correlationId)
    {
        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            ReservationId = reservation.Id,
            Event = eventName,
            Status = reservation.Status.ToString(),
            Timestamp = DateTime.UtcNow,
            CorrelationId = correlationId
        });
    }

    private static string ResolveCorrelationId(HttpContext http)
    {
        var correlationId = http.Request.Headers["X-Correlation-Id"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        http.Response.Headers["X-Correlation-Id"] = correlationId;
        return correlationId;
    }
}
