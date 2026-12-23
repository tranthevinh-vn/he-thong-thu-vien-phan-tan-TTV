using Library.Api.Security;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Library.Data.Entities;
using Library.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Library.Contracts.Options;

namespace Library.Api.Endpoints;

public static class TransfersEndpoints
{
    public static IEndpointRouteBuilder MapTransfersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/transfers").WithTags("Transfers");

        group.MapGet("/", async (string? status, LibraryDbContext db, CancellationToken ct) =>
        {
            var query = db.TransferRequests.AsNoTracking()
                .Include(t => t.BookCopy).ThenInclude(c => c.Book)
                .Include(t => t.FromBranch)
                .Include(t => t.ToBranch)
                .Include(t => t.RequestedByUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TransferStatus>(status, true, out var parsed))
            {
                query = query.Where(t => t.Status == parsed);
            }

            var items = await query.OrderByDescending(t => t.CreatedAt).Take(200).ToListAsync(ct);
            return Results.Ok(items.Select(ToDto).ToList());
        })
        .WithName("GetTransfers");

        group.MapPost("/", async (CreateTransferRequest request, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var auth = await ResolveLibrarianAsync(http, db, ct);
            if (auth.Error is not null)
            {
                return auth.Error;
            }

            var copy = await db.BookCopies.Include(c => c.Book).FirstOrDefaultAsync(c => c.Id == request.BookCopyId && !c.IsArchived, ct);
            if (copy is null)
            {
                return Results.BadRequest(new { error = "Báº£n sÃ¡ch khÃ´ng tá»“n táº¡i." });
            }

            if (copy.BranchId is null)
            {
                return Results.Conflict(new { error = "Báº£n sÃ¡ch chÆ°a Ä‘Æ°á»£c phÃ¢n chi nhÃ¡nh." });
            }

            if (copy.BranchId == request.ToBranchId)
            {
                return Results.BadRequest(new { error = "Chi nhÃ¡nh Ä‘Ã­ch pháº£i khÃ¡c chi nhÃ¡nh hiá»‡n táº¡i." });
            }

            if (copy.Status != BookCopyStatus.Available)
            {
                return Results.Conflict(new { error = "Chá»‰ cÃ³ thá»ƒ luÃ¢n chuyá»ƒn báº£n sÃ¡ch Ä‘ang sáºµn sÃ ng." });
            }

            var toBranch = await db.Branches.FirstOrDefaultAsync(b => b.Id == request.ToBranchId && b.IsActive, ct);
            if (toBranch is null)
            {
                return Results.BadRequest(new { error = "Chi nhÃ¡nh Ä‘Ã­ch khÃ´ng tá»“n táº¡i." });
            }

            if (await db.TransferRequests.AnyAsync(t => t.BookCopyId == copy.Id && (t.Status == TransferStatus.Pending || t.Status == TransferStatus.Approved), ct))
            {
                return Results.Conflict(new { error = "Báº£n sÃ¡ch Ä‘ang cÃ³ yÃªu cáº§u luÃ¢n chuyá»ƒn chÆ°a hoÃ n táº¥t." });
            }

            var now = DateTime.UtcNow;
            var transfer = new TransferRequest
            {
                Id = Guid.NewGuid(),
                BookCopyId = copy.Id,
                FromBranchId = copy.BranchId.Value,
                ToBranchId = toBranch.Id,
                RequestedByUserId = auth.UserId!.Value,
                Status = TransferStatus.Pending,
                Note = request.Note?.Trim(),
                CreatedAt = now
            };
            copy.Status = BookCopyStatus.InTransit;
            db.TransferRequests.Add(transfer);
            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = auth.UserId.Value,
                Title = "ÄÃ£ táº¡o yÃªu cáº§u luÃ¢n chuyá»ƒn",
                Message = $"YÃªu cáº§u chuyá»ƒn cuá»‘n \"{copy.Book.Title}\" Ä‘áº¿n {toBranch.Name} Ä‘ang chá» duyá»‡t.",
                Type = NotificationType.Transfer,
                CreatedAt = now
            });
            await db.SaveChangesAsync(ct);

            var created = await db.TransferRequests.AsNoTracking()
                .Include(t => t.BookCopy).ThenInclude(c => c.Book)
                .Include(t => t.FromBranch)
                .Include(t => t.ToBranch)
                .Include(t => t.RequestedByUser)
                .FirstAsync(t => t.Id == transfer.Id, ct);
            return Results.Created($"/transfers/{transfer.Id}", ToDto(created));
        })
        .WithName("CreateTransfer")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/approve", (Guid id, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
            ProcessAsync(id, TransferStatus.Approved, db, http, ct))
        .WithName("ApproveTransfer")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/reject", (Guid id, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
            ProcessAsync(id, TransferStatus.Rejected, db, http, ct))
        .WithName("RejectTransfer")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/{id:guid}/complete", async (Guid id, LibraryDbContext db, HttpContext http, IOptions<ReservationOptions> options, CancellationToken ct) =>
        {
            var auth = await ResolveLibrarianAsync(http, db, ct);
            if (auth.Error is not null)
            {
                return auth.Error;
            }

            var transfer = await db.TransferRequests
                .Include(t => t.BookCopy).ThenInclude(c => c.Book)
                .Include(t => t.ToBranch)
                .FirstOrDefaultAsync(t => t.Id == id, ct);
            if (transfer is null)
            {
                return Results.NotFound();
            }

            if (transfer.Status != TransferStatus.Approved)
            {
                return Results.Conflict(new { error = "Chá»‰ cÃ³ thá»ƒ hoÃ n táº¥t yÃªu cáº§u Ä‘Ã£ Ä‘Æ°á»£c duyá»‡t." });
            }

            var now = DateTime.UtcNow;
            var bookId = transfer.BookCopy.BookId;
            transfer.Status = TransferStatus.Completed;
            transfer.ProcessedAt = now;
            transfer.ProcessedByUserId = auth.UserId;
            transfer.BookCopy.BranchId = transfer.ToBranchId;
            transfer.BookCopy.Status = BookCopyStatus.Available;

            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = transfer.RequestedByUserId,
                Title = "LuÃ¢n chuyá»ƒn hoÃ n táº¥t",
                Message = $"Cuá»‘n \"{transfer.BookCopy.Book.Title}\" Ä‘Ã£ Ä‘Æ°á»£c chuyá»ƒn Ä‘áº¿n {transfer.ToBranch.Name}.",
                Type = NotificationType.Transfer,
                CreatedAt = now
            });

            await db.SaveChangesAsync(ct);

            try
            {
                using var scope = http.RequestServices.CreateScope();
                var allocDb = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
                await WaitlistAllocator.TryAllocateNextAsync(allocDb, bookId, DateTime.UtcNow, Guid.NewGuid().ToString("N"), options.Value.HoldHours, ct);
            }
            catch
            {
            }

            var updated = await db.TransferRequests.AsNoTracking()
                .Include(t => t.BookCopy).ThenInclude(c => c.Book)
                .Include(t => t.FromBranch)
                .Include(t => t.ToBranch)
                .Include(t => t.RequestedByUser)
                .FirstAsync(t => t.Id == id, ct);
            return Results.Ok(ToDto(updated));
        })
        .WithName("CompleteTransfer")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    private static async Task<IResult> ProcessAsync(Guid id, TransferStatus target, LibraryDbContext db, HttpContext http, CancellationToken ct)
    {
        var auth = await ResolveLibrarianAsync(http, db, ct);
        if (auth.Error is not null)
        {
            return auth.Error;
        }

        var transfer = await db.TransferRequests
            .Include(t => t.BookCopy).ThenInclude(c => c.Book)
            .Include(t => t.FromBranch)
            .Include(t => t.ToBranch)
            .Include(t => t.RequestedByUser)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (transfer is null)
        {
            return Results.NotFound();
        }

        if (transfer.Status != TransferStatus.Pending)
        {
            return Results.Conflict(new { error = "YÃªu cáº§u luÃ¢n chuyá»ƒn Ä‘Ã£ Ä‘Æ°á»£c xá»­ lÃ½." });
        }

        var now = DateTime.UtcNow;
        transfer.Status = target;
        transfer.ProcessedAt = now;
        transfer.ProcessedByUserId = auth.UserId;

        if (target == TransferStatus.Rejected)
        {
            transfer.BookCopy.Status = BookCopyStatus.Available;
        }

        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = transfer.RequestedByUserId,
            Title = target == TransferStatus.Approved ? "YÃªu cáº§u luÃ¢n chuyá»ƒn Ä‘Æ°á»£c duyá»‡t" : "YÃªu cáº§u luÃ¢n chuyá»ƒn bá»‹ tá»« chá»‘i",
            Message = $"YÃªu cáº§u chuyá»ƒn cuá»‘n \"{transfer.BookCopy.Book.Title}\" Ä‘áº¿n {transfer.ToBranch.Name} {(target == TransferStatus.Approved ? "Ä‘Ã£ Ä‘Æ°á»£c duyá»‡t." : "Ä‘Ã£ bá»‹ tá»« chá»‘i.")}",
            Type = NotificationType.Transfer,
            CreatedAt = now
        });

        await db.SaveChangesAsync(ct);
        return Results.Ok(ToDto(transfer));
    }

    private static async Task<(Guid? UserId, IResult? Error)> ResolveLibrarianAsync(HttpContext http, LibraryDbContext db, CancellationToken ct)
    {
        if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
        {
            return (null, Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized));
        }

        var isLibrarian = await db.Users.AnyAsync(u => u.Id == userId && u.Role == "Librarian", ct);
        return isLibrarian
            ? (userId, null)
            : (null, Results.Json(new { error = "Chá»‰ thá»§ thÆ° má»›i Ä‘Æ°á»£c thá»±c hiá»‡n thao tÃ¡c nÃ y." }, statusCode: StatusCodes.Status403Forbidden));
    }

    private static TransferDto ToDto(TransferRequest t) => new()
    {
        Id = t.Id,
        BookCopyId = t.BookCopyId,
        BookTitle = t.BookCopy?.Book?.Title ?? string.Empty,
        FromBranchId = t.FromBranchId,
        FromBranchName = t.FromBranch?.Name ?? string.Empty,
        ToBranchId = t.ToBranchId,
        ToBranchName = t.ToBranch?.Name ?? string.Empty,
        RequestedByName = t.RequestedByUser?.Name,
        Status = t.Status,
        Note = t.Note,
        CreatedAt = t.CreatedAt,
        ProcessedAt = t.ProcessedAt
    };
}
