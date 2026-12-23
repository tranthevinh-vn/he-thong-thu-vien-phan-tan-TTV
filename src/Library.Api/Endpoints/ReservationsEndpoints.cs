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
using Library.Data.Services;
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
                .Where(b => b.Id == request.BookId && !b.IsArchived)
                .Select(b => b.Title)
                .FirstOrDefaultAsync(ct);

            if (bookTitle is null)
            {
                return Results.BadRequest(new { error = "Sách không tồn tại." });
            }

            if (request.BranchId is not null
                && !await db.Branches.AnyAsync(b => b.Id == request.BranchId && b.IsActive, ct))
            {
                return Results.BadRequest(new { error = "Chi nhánh không tồn tại hoặc đã ngừng hoạt động." });
            }

            const string duplicateError = "Bạn đã có đơn đặt mượn đang hoạt động cho cuốn sách này.";
            var hasActiveReservation = await db.Reservations.AnyAsync(
                r => r.UserId == request.UserId
                    && r.BookId == request.BookId
                    && (r.Status == ReservationStatus.Pending
                        || r.Status == ReservationStatus.Reserved
                        || r.Status == ReservationStatus.Borrowed
                        || r.Status == ReservationStatus.Waitlisted),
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
                BranchId = request.BranchId,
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
                BranchId = request.BranchId,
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

            var branchName = request.BranchId is null
                ? null
                : await db.Branches.Where(b => b.Id == request.BranchId).Select(b => b.Name).FirstOrDefaultAsync(ct);

            var body = new ReservationDto
            {
                Id = reservation.Id,
                UserId = reservation.UserId,
                BookId = reservation.BookId,
                BookTitle = bookTitle,
                BranchId = reservation.BranchId,
                BranchName = branchName,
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

            await PopulateWaitlistPositionsAsync(db, items, ct);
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
                .FirstOrDefaultAsync(ct);

            if (dto is null)
            {
                return Results.NotFound();
            }

            await PopulateWaitlistPositionsAsync(db, new List<ReservationDto> { dto }, ct);
            return Results.Ok(dto);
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

        group.MapPost("/{id:guid}/cancel", async (Guid id, LibraryDbContext db, HttpContext http, IOptions<ReservationOptions> options, CancellationToken ct) =>
        {
            var header = http.Request.Headers["X-User-Id"].FirstOrDefault();
            if (!Guid.TryParse(header, out var requesterId))
            {
                return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.BookCopy)
                .Include(r => r.Branch)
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
                return Results.Conflict(new { error = "Chỉ có thể hủy đơn đang chờ xử lý, đang giữ sách hoặc đang chờ sách." });
            }

            var correlationId = ResolveCorrelationId(http);
            var now = DateTime.UtcNow;
            var oldStatus = reservation.Status;
            var released = reservation.BookCopy is { Status: BookCopyStatus.Reserved };
            var bookId = reservation.BookId;

            reservation.Status = ReservationStatus.Cancelled;
            reservation.RejectReason = "Người đọc hủy đơn";
            reservation.ProcessedAt = now;

            if (released && reservation.BookCopy is not null)
            {
                reservation.BookCopy.Status = BookCopyStatus.Available;
            }

            var entry = await db.WaitlistEntries.FirstOrDefaultAsync(w => w.ReservationId == reservation.Id, ct);
            if (entry is not null && entry.Status is WaitlistStatus.Waiting or WaitlistStatus.Offered)
            {
                entry.Status = WaitlistStatus.Cancelled;
                entry.UpdatedAt = now;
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

            if (released)
            {
                await TryAllocateAsync(db, bookId, options.Value.HoldHours, correlationId, ct);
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
                .Include(r => r.Branch)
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

            var entry = await db.WaitlistEntries.FirstOrDefaultAsync(w => w.ReservationId == reservation.Id, ct);
            if (entry is not null)
            {
                entry.Status = WaitlistStatus.Fulfilled;
                entry.UpdatedAt = now;
            }

            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = reservation.UserId,
                Title = "Mượn sách thành công",
                Message = $"Bạn đã mượn cuốn \"{reservation.Book.Title}\". Hạn trả: {reservation.DueDate:dd/MM/yyyy}.",
                Type = NotificationType.General,
                ReservationId = reservation.Id,
                CreatedAt = now
            });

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

        group.MapPost("/{id:guid}/return", async (Guid id, LibraryDbContext db, HttpContext http, IOptions<ReservationOptions> options, CancellationToken ct) =>
        {
            var authError = await RequireLibrarianAsync(http, db, ct);
            if (authError is not null)
            {
                return authError;
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.BookCopy)
                .Include(r => r.Branch)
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
            var bookId = reservation.BookId;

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

            await TryAllocateAsync(db, bookId, options.Value.HoldHours, correlationId, ct);
            return Results.Ok(ToDto(reservation));
        })
        .WithName("ReturnReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/renew", async (Guid id, LibraryDbContext db, HttpContext http, IOptions<ReminderOptions> reminderOptions, CancellationToken ct) =>
        {
            var header = http.Request.Headers["X-User-Id"].FirstOrDefault();
            if (!Guid.TryParse(header, out var requesterId))
            {
                return Results.Json(new { error = "Thiếu thông tin người dùng." }, statusCode: StatusCodes.Status401Unauthorized);
            }

            var reservation = await db.Reservations
                .Include(r => r.Book)
                .Include(r => r.Branch)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
            if (reservation is null)
            {
                return Results.NotFound();
            }

            if (reservation.UserId != requesterId)
            {
                return Results.Json(new { error = "Bạn chỉ có thể gia hạn đơn của mình." }, statusCode: StatusCodes.Status403Forbidden);
            }

            if (!ReservationStateMachine.CanRenew(reservation.Status))
            {
                return Results.Conflict(new { error = "Chỉ có thể gia hạn đơn đang mượn." });
            }

            var now = DateTime.UtcNow;
            if (reservation.DueDate is null || reservation.DueDate < now)
            {
                return Results.Conflict(new { error = "Đơn đã quá hạn, không thể gia hạn." });
            }

            var maxRenewals = Math.Max(1, reminderOptions.Value.MaxRenewals);
            if (reservation.RenewCount >= maxRenewals)
            {
                return Results.Conflict(new { error = $"Mỗi đơn chỉ được gia hạn tối đa {maxRenewals} lần." });
            }

            if (await db.WaitlistEntries.AnyAsync(w => w.BookId == reservation.BookId && w.Status == WaitlistStatus.Waiting, ct))
            {
                return Results.Conflict(new { error = "Sách đang có người chờ, không thể gia hạn." });
            }

            var days = Math.Max(1, reminderOptions.Value.RenewalDays);
            reservation.DueDate = reservation.DueDate.Value.AddDays(days);
            reservation.RenewCount++;
            reservation.RenewedAt = now;

            var correlationId = ResolveCorrelationId(http);
            AddAuditLog(db, reservation, "reservation.renewed", correlationId);
            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = reservation.UserId,
                Title = "Gia hạn sách thành công",
                Message = $"Cuốn \"{reservation.Book.Title}\" được gia hạn thêm {days} ngày. Hạn trả mới: {reservation.DueDate:dd/MM/yyyy}.",
                Type = NotificationType.Renewed,
                ReservationId = reservation.Id,
                CreatedAt = now
            });

            await db.SaveChangesAsync(ct);
            return Results.Ok(ToDto(reservation));
        })
        .WithName("RenewReservation")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    public static async Task PopulateWaitlistPositionsAsync(LibraryDbContext db, List<ReservationDto> items, CancellationToken ct)
    {
        var waitlisted = items.Where(i => i.Status == ReservationStatus.Waitlisted).ToList();
        if (waitlisted.Count == 0)
        {
            return;
        }

        var bookIds = waitlisted.Select(i => i.BookId).Distinct().ToList();
        var entries = await db.WaitlistEntries
            .AsNoTracking()
            .Where(w => bookIds.Contains(w.BookId) && w.Status == WaitlistStatus.Waiting)
            .OrderBy(w => w.CreatedAt)
            .ThenBy(w => w.Id)
            .Select(w => new { w.Id, w.ReservationId, w.BookId, w.CreatedAt })
            .ToListAsync(ct);

        foreach (var item in waitlisted)
        {
            var index = entries.FindIndex(e => e.ReservationId == item.Id);
            if (index >= 0)
            {
                var earlier = entries
                    .Where(e => e.BookId == item.BookId && e.Id != entries[index].Id)
                    .Count(e => e.CreatedAt < entries[index].CreatedAt || (e.CreatedAt == entries[index].CreatedAt && e.Id.CompareTo(entries[index].Id) < 0));
                item.WaitlistPosition = earlier + 1;
            }
        }
    }

    private static async Task TryAllocateAsync(LibraryDbContext db, Guid bookId, int holdHours, string correlationId, CancellationToken ct)
    {
        try
        {
            await WaitlistAllocator.TryAllocateNextAsync(db, bookId, DateTime.UtcNow, correlationId, holdHours, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
        }
    }

    private static ReservationDto ToDto(Reservation reservation) => new()
    {
        Id = reservation.Id,
        UserId = reservation.UserId,
        BookId = reservation.BookId,
        BookTitle = reservation.Book?.Title ?? string.Empty,
        BranchId = reservation.BranchId,
        BranchName = reservation.Branch?.Name,
        Status = reservation.Status,
        CreatedAt = reservation.CreatedAt,
        ProcessedAt = reservation.ProcessedAt,
        BorrowedAt = reservation.BorrowedAt,
        DueDate = reservation.DueDate,
        ReturnedAt = reservation.ReturnedAt,
        RejectReason = reservation.RejectReason,
        RenewCount = reservation.RenewCount,
        RenewedAt = reservation.RenewedAt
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
