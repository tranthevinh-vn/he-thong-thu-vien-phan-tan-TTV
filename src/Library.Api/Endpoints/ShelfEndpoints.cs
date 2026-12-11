using Library.Contracts.Dtos;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class ShelfEndpoints
{
    public static IEndpointRouteBuilder MapShelfEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/shelves").WithTags("Shelves");

        group.MapGet("/", async (LibraryDbContext db, CancellationToken ct) =>
        {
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

            return Results.Ok(shelves);
        })
        .WithName("GetShelves");

        return app;
    }
}
