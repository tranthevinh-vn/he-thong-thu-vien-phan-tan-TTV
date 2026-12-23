using Library.Api.Services;
using Library.Contracts.Dtos;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class ShelfEndpoints
{
    public static IEndpointRouteBuilder MapShelfEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/shelves").WithTags("Shelves");

        group.MapGet("/", async (LibraryDbContext db, ICacheService cache, CancellationToken ct) =>
        {
            const string cacheKey = "shelves:all";
            var cached = await cache.GetAsync<List<ShelfDto>>(cacheKey, ct);
            if (cached is not null)
            {
                return Results.Ok(cached);
            }

            var shelves = await db.Shelves
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new ShelfDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    AreaCode = s.AreaCode,
                    Animal = s.Animal,
                    Description = s.Description,
                    IsRestocking = s.IsRestocking,
                    BookCount = s.Books.Count
                })
                .ToListAsync(ct);

            await cache.SetAsync(cacheKey, shelves, TimeSpan.FromMinutes(5), ct);
            return Results.Ok(shelves);
        })
        .WithName("GetShelves");

        return app;
    }
}
