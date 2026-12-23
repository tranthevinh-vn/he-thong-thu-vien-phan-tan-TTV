using Library.Api.Security;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class BranchesEndpoints
{
    public static IEndpointRouteBuilder MapBranchesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/branches").WithTags("Branches");

        group.MapGet("/", async (bool? includeInactive, LibraryDbContext db, CancellationToken ct) =>
        {
            var query = db.Branches.AsNoTracking();
            if (includeInactive != true)
            {
                query = query.Where(b => b.IsActive);
            }

            var items = await query
                .OrderBy(b => b.Name)
                .Select(b => new BranchDto
                {
                    Id = b.Id,
                    Code = b.Code,
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone,
                    IsActive = b.IsActive,
                    CopyCount = b.BookCopies.Count(c => !c.IsArchived),
                    AvailableCopyCount = b.BookCopies.Count(c => !c.IsArchived && c.Status == BookCopyStatus.Available)
                })
                .ToListAsync(ct);

            return Results.Ok(items);
        })
        .WithName("GetBranches");

        group.MapPost("/", async (BranchUpsertRequest request, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var authError = await RequireLibrarianAsync(http, db, ct);
            if (authError is not null)
            {
                return authError;
            }

            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { error = "MÃ£ vÃ  tÃªn chi nhÃ¡nh lÃ  báº¯t buá»™c." });
            }

            var code = request.Code.Trim().ToUpperInvariant();
            if (await db.Branches.AnyAsync(b => b.Code == code, ct))
            {
                return Results.Conflict(new { error = "MÃ£ chi nhÃ¡nh Ä‘Ã£ tá»“n táº¡i." });
            }

            var branch = new Branch
            {
                Id = Guid.NewGuid(),
                Code = code,
                Name = request.Name.Trim(),
                Address = request.Address?.Trim() ?? string.Empty,
                Phone = request.Phone?.Trim() ?? string.Empty,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            db.Branches.Add(branch);
            await db.SaveChangesAsync(ct);

            return Results.Created($"/branches/{branch.Id}", ToDto(branch, 0, 0));
        })
        .WithName("CreateBranch")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPut("/{id:guid}", async (Guid id, BranchUpsertRequest request, LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var authError = await RequireLibrarianAsync(http, db, ct);
            if (authError is not null)
            {
                return authError;
            }

            var branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (branch is null)
            {
                return Results.NotFound();
            }

            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            {
                return Results.BadRequest(new { error = "MÃ£ vÃ  tÃªn chi nhÃ¡nh lÃ  báº¯t buá»™c." });
            }

            var code = request.Code.Trim().ToUpperInvariant();
            if (await db.Branches.AnyAsync(b => b.Id != id && b.Code == code, ct))
            {
                return Results.Conflict(new { error = "MÃ£ chi nhÃ¡nh Ä‘Ã£ tá»“n táº¡i." });
            }

            branch.Code = code;
            branch.Name = request.Name.Trim();
            branch.Address = request.Address?.Trim() ?? string.Empty;
            branch.Phone = request.Phone?.Trim() ?? string.Empty;
            branch.IsActive = request.IsActive;
            await db.SaveChangesAsync(ct);

            return Results.Ok(ToDto(branch, 0, 0));
        })
        .WithName("UpdateBranch")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    internal static async Task<IResult?> RequireLibrarianAsync(HttpContext http, LibraryDbContext db, CancellationToken ct)
    {
        if (!Guid.TryParse(http.Request.Headers["X-User-Id"].FirstOrDefault(), out var userId))
        {
            return Results.Json(new { error = "Thiáº¿u thÃ´ng tin ngÆ°á»i dÃ¹ng." }, statusCode: StatusCodes.Status401Unauthorized);
        }

        var isLibrarian = await db.Users.AnyAsync(u => u.Id == userId && u.Role == "Librarian", ct);
        return isLibrarian
            ? null
            : Results.Json(new { error = "Chá»‰ thá»§ thÆ° má»›i Ä‘Æ°á»£c thá»±c hiá»‡n thao tÃ¡c nÃ y." }, statusCode: StatusCodes.Status403Forbidden);
    }

    private static BranchDto ToDto(Branch branch, int copyCount, int availableCount) => new()
    {
        Id = branch.Id,
        Code = branch.Code,
        Name = branch.Name,
        Address = branch.Address,
        Phone = branch.Phone,
        IsActive = branch.IsActive,
        CopyCount = copyCount,
        AvailableCopyCount = availableCount
    };
}
