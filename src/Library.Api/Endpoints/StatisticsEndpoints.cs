using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class StatisticsEndpoints
{
    public static IEndpointRouteBuilder MapStatisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/statistics").WithTags("Statistics");

        group.MapGet("/reservations", async (LibraryDbContext db, CancellationToken ct) =>
        {
            var counts = await db.Reservations
                .AsNoTracking()
                .GroupBy(r => r.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            var today = DateTime.UtcNow.Date;
            var todayCreated = await db.Reservations
                .AsNoTracking()
                .CountAsync(r => r.CreatedAt >= today, ct);

            int CountOf(ReservationStatus status) =>
                counts.FirstOrDefault(x => x.Status == status)?.Count ?? 0;

            var dto = new ReservationStatisticsDto
            {
                Total = counts.Sum(x => x.Count),
                Pending = CountOf(ReservationStatus.Pending),
                Reserved = CountOf(ReservationStatus.Reserved),
                Rejected = CountOf(ReservationStatus.Rejected),
                Borrowed = CountOf(ReservationStatus.Borrowed),
                Returned = CountOf(ReservationStatus.Returned),
                Cancelled = CountOf(ReservationStatus.Cancelled),
                Waitlisted = CountOf(ReservationStatus.Waitlisted),
                TodayCreated = todayCreated
            };

            return Results.Ok(dto);
        })
        .WithName("GetReservationStatistics");

        return app;
    }
}
