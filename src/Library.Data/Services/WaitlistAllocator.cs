using System.Text.Json;
using Library.Contracts.Enums;
using Library.Contracts.Events;
using Library.Contracts.Messaging;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Library.Data.Services;

public static class WaitlistAllocator
{
    public static async Task<WaitlistEntry?> TryAllocateNextAsync(
        LibraryDbContext db,
        Guid bookId,
        DateTime now,
        string correlationId,
        int holdHours = 48,
        CancellationToken ct = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var connection = db.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(ct);
        }

        var entryId = await FindLockedWaitingEntryAsync(db, connection, bookId, ct);
        if (entryId is null)
        {
            await tx.RollbackAsync(ct);
            return null;
        }

        var entry = await db.WaitlistEntries
            .Include(x => x.Reservation)
            .Include(x => x.User)
            .Include(x => x.Book)
            .FirstAsync(x => x.Id == entryId.Value, ct);

        if (entry.Status != WaitlistStatus.Waiting || entry.Reservation.Status != ReservationStatus.Waitlisted)
        {
            await tx.RollbackAsync(ct);
            return null;
        }

        var copyId = await FindAvailableCopyForUpdateAsync(db, connection, bookId, entry.BranchId, ct)
            ?? await FindAvailableCopyForUpdateAsync(db, connection, bookId, null, ct);

        if (copyId is null)
        {
            await tx.RollbackAsync(ct);
            return null;
        }

        var copy = await db.BookCopies
            .Include(c => c.Branch)
            .FirstAsync(c => c.Id == copyId.Value, ct);

        var reservation = entry.Reservation;
        copy.Status = BookCopyStatus.Reserved;
        reservation.Status = ReservationStatus.Reserved;
        reservation.BookCopyId = copy.Id;
        reservation.BranchId = copy.BranchId;
        reservation.ProcessedAt = now;
        reservation.RejectReason = null;

        entry.Status = WaitlistStatus.Offered;
        entry.OfferedAt = now;
        entry.ExpiresAt = now.AddHours(Math.Max(1, holdHours));
        entry.UpdatedAt = now;

        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = reservation.UserId,
            Title = "Sách đã sẵn sàng để nhận",
            Message = $"Bạn đã đến lượt nhận cuốn \"{entry.Book.Title}\" tại {copy.Branch?.Name ?? "chi nhánh"}. Vui lòng nhận trong {Math.Max(1, holdHours)} giờ.",
            Type = NotificationType.WaitlistOffered,
            ReservationId = reservation.Id,
            CreatedAt = now
        });

        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            ReservationId = reservation.Id,
            Event = "reservation.waitlist-offered",
            Status = reservation.Status.ToString(),
            Timestamp = now,
            CorrelationId = correlationId
        });

        var evt = new ReservationStatusChanged
        {
            MessageId = Guid.NewGuid(),
            ReservationId = reservation.Id,
            OldStatus = ReservationStatus.Waitlisted.ToString(),
            NewStatus = ReservationStatus.Reserved.ToString(),
            Reason = "Đến lượt nhận sách từ danh sách chờ",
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

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return entry;
    }

    private static async Task<Guid?> FindLockedWaitingEntryAsync(LibraryDbContext db, System.Data.Common.DbConnection connection, Guid bookId, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
        cmd.CommandText = """
            SELECT "Id"
            FROM "WaitlistEntries"
            WHERE "BookId" = @bookId AND "Status" = 'Waiting'
            ORDER BY "CreatedAt", "Id"
            LIMIT 1
            FOR UPDATE SKIP LOCKED
            """;
        var p = cmd.CreateParameter();
        p.ParameterName = "@bookId";
        p.Value = bookId;
        cmd.Parameters.Add(p);
        var result = await cmd.ExecuteScalarAsync(ct);
        return result is Guid id ? id : null;
    }

    private static async Task<Guid?> FindAvailableCopyForUpdateAsync(LibraryDbContext db, System.Data.Common.DbConnection connection, Guid bookId, Guid? branchId, CancellationToken ct)
    {
        await using var cmd = connection.CreateCommand();
        cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
        cmd.CommandText = branchId is null
            ? """
              SELECT "Id" FROM "BookCopies"
              WHERE "BookId" = @bookId AND "Status" = 'Available' AND NOT "IsArchived"
              ORDER BY "Id" LIMIT 1 FOR UPDATE SKIP LOCKED
              """
            : """
              SELECT "Id" FROM "BookCopies"
              WHERE "BookId" = @bookId AND "BranchId" = @branchId AND "Status" = 'Available' AND NOT "IsArchived"
              ORDER BY "Id" LIMIT 1 FOR UPDATE SKIP LOCKED
              """;
        var p = cmd.CreateParameter();
        p.ParameterName = "@bookId";
        p.Value = bookId;
        cmd.Parameters.Add(p);
        if (branchId is not null)
        {
            var b = cmd.CreateParameter();
            b.ParameterName = "@branchId";
            b.Value = branchId.Value;
            cmd.Parameters.Add(b);
        }
        var result = await cmd.ExecuteScalarAsync(ct);
        return result is Guid id ? id : null;
    }
}
