using Library.Api.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class BooksEndpoints
{
    public static IEndpointRouteBuilder MapBooksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/books").WithTags("Books");

        group.MapGet("/", async (
            LibraryDbContext db,
            ICacheService cache,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10,
            string? q = null,
            string? category = null,
            Guid? shelfId = null,
            bool availableOnly = false,
            string? author = null,
            string? publisher = null,
            int? yearFrom = null,
            int? yearTo = null,
            Guid? branchId = null,
            string? sort = null,
            bool includeArchived = false,
            bool featuredOnly = false) =>
        {
            if (page < 1) page = 1;
            if (pageSize is < 1 or > 100) pageSize = 10;

            static string Clean(string? value) => (value ?? string.Empty).Trim().ToLowerInvariant();
            var cacheKey = $"books:list:{page}:{pageSize}:{Clean(q)}:{Clean(category)}:{shelfId}:{availableOnly}:{Clean(author)}:{Clean(publisher)}:{yearFrom}:{yearTo}:{branchId}:{Clean(sort)}:{includeArchived}:{featuredOnly}";
            var cached = await cache.GetAsync<PagedResult<BookDto>>(cacheKey, ct);
            if (cached is not null)
            {
                return Results.Ok(cached);
            }

            var query = db.Books.AsNoTracking();
            if (!includeArchived)
            {
                query = query.Where(b => !b.IsArchived);
            }

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = $"%{q.Trim()}%";
                query = query.Where(b =>
                    EF.Functions.ILike(b.Title, term) ||
                    EF.Functions.ILike(b.Author, term) ||
                    EF.Functions.ILike(b.Isbn, term) ||
                    EF.Functions.ILike(b.Category, term) ||
                    EF.Functions.ILike(b.Publisher, term) ||
                    EF.Functions.ILike(b.Description, term));
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                var term = $"%{author.Trim()}%";
                query = query.Where(b => EF.Functions.ILike(b.Author, term));
            }

            if (!string.IsNullOrWhiteSpace(publisher))
            {
                var term = $"%{publisher.Trim()}%";
                query = query.Where(b => EF.Functions.ILike(b.Publisher, term));
            }

            if (yearFrom is not null)
            {
                query = query.Where(b => b.PublishYear >= yearFrom);
            }

            if (yearTo is not null)
            {
                query = query.Where(b => b.PublishYear <= yearTo);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var selectedCategory = category.Trim();
                query = query.Where(b => b.Category == selectedCategory);
            }

            if (shelfId is not null)
            {
                query = query.Where(b => b.ShelfId == shelfId);
            }

            if (featuredOnly)
            {
                query = query.Where(b => b.IsFeatured);
            }

            if (branchId is not null)
            {
                query = query.Where(b => b.Copies.Any(c => !c.IsArchived && c.BranchId == branchId));
            }

            if (availableOnly)
            {
                query = branchId is null
                    ? query.Where(b => b.Copies.Any(c => !c.IsArchived && c.Status == BookCopyStatus.Available))
                    : query.Where(b => b.Copies.Any(c => !c.IsArchived && c.Status == BookCopyStatus.Available && c.BranchId == branchId));
            }

            var total = await query.CountAsync(ct);

            query = (sort ?? string.Empty).Trim().ToLowerInvariant() switch
            {
                "year_desc" or "year" => query.OrderByDescending(b => b.PublishYear).ThenBy(b => b.Title),
                "year_asc" => query.OrderBy(b => b.PublishYear).ThenBy(b => b.Title),
                "title_desc" => query.OrderByDescending(b => b.Title),
                "newest" => query.OrderByDescending(b => b.CreatedAt).ThenBy(b => b.Title),
                _ => query.OrderBy(b => b.Title)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Isbn = b.Isbn,
                    Category = b.Category,
                    Description = b.Description,
                    Publisher = b.Publisher,
                    PublishYear = b.PublishYear,
                    CoverTheme = b.CoverTheme,
                    CoverImageUrl = b.CoverImageUrl,
                    PreviewPdfUrl = b.PreviewPdfUrl,
                    PreviewPageCount = b.PreviewPageCount,
                    ShelfId = b.ShelfId,
                    ShelfName = b.Shelf != null ? b.Shelf.Name : null,
                    IsArchived = b.IsArchived,
                    IsFeatured = b.IsFeatured,
                    CreatedAt = b.CreatedAt,
                    TotalCopies = b.Copies.Count(c => !c.IsArchived),
                    AvailableCopies = b.Copies.Count(c => !c.IsArchived && c.Status == BookCopyStatus.Available)
                })
                .ToListAsync(ct);

            var result = new PagedResult<BookDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                Total = total
            };

            await cache.SetAsync(cacheKey, result, TimeSpan.FromSeconds(15), ct);
            return Results.Ok(result);
        })
        .WithName("GetBooks");

        group.MapGet("/categories", async (LibraryDbContext db, ICacheService cache, CancellationToken ct) =>
        {
            const string cacheKey = "books:categories";
            var cached = await cache.GetAsync<List<string>>(cacheKey, ct);
            if (cached is not null)
            {
                return Results.Ok(cached);
            }

            var categories = await db.Books
                .AsNoTracking()
                .Where(b => !b.IsArchived)
                .Select(b => b.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync(ct);

            await cache.SetAsync(cacheKey, categories, TimeSpan.FromMinutes(5), ct);
            return Results.Ok(categories);
        })
        .WithName("GetBookCategories");

        group.MapGet("/{id:guid}/recommendations", async (Guid id, int? take, LibraryDbContext db, CancellationToken ct) =>
        {
            var book = await db.Books.AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new { b.Category, b.ShelfId, b.Publisher })
                .FirstOrDefaultAsync(ct);
            if (book is null)
            {
                return Results.NotFound();
            }

            var limit = Math.Clamp(take ?? 4, 1, 12);
            var items = await db.Books.AsNoTracking()
                .Where(b => !b.IsArchived && b.Id != id &&
                    (b.Category == book.Category || (book.ShelfId != null && b.ShelfId == book.ShelfId) || (book.Publisher != "" && b.Publisher == book.Publisher)))
                .OrderByDescending(b => b.Copies.Count(c => !c.IsArchived && c.Status == BookCopyStatus.Available))
                .ThenBy(b => b.Title)
                .Take(limit)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    Isbn = b.Isbn,
                    Category = b.Category,
                    Description = b.Description,
                    Publisher = b.Publisher,
                    PublishYear = b.PublishYear,
                    CoverTheme = b.CoverTheme,
                    CoverImageUrl = b.CoverImageUrl,
                    PreviewPdfUrl = b.PreviewPdfUrl,
                    PreviewPageCount = b.PreviewPageCount,
                    ShelfId = b.ShelfId,
                    ShelfName = b.Shelf != null ? b.Shelf.Name : null,
                    IsFeatured = b.IsFeatured,
                    CreatedAt = b.CreatedAt,
                    TotalCopies = b.Copies.Count(c => !c.IsArchived),
                    AvailableCopies = b.Copies.Count(c => !c.IsArchived && c.Status == BookCopyStatus.Available)
                })
                .ToListAsync(ct);

            return Results.Ok(items);
        })
        .WithName("GetBookRecommendations");

        group.MapGet("/{id:guid}", async (Guid id, LibraryDbContext db, ICacheService cache, CancellationToken ct) =>
        {
            var cacheKey = $"books:detail:{id}";
            var cached = await cache.GetAsync<BookDetailDto>(cacheKey, ct);
            if (cached is not null)
            {
                return Results.Ok(cached);
            }

            var entity = await db.Books
                .AsNoTracking()
                .Include(b => b.Shelf)
                .Include(b => b.Copies)
                    .ThenInclude(c => c.Branch)
                .FirstOrDefaultAsync(b => b.Id == id, ct);

            if (entity is null)
            {
                return Results.NotFound();
            }

            var activeCopies = entity.Copies.Where(c => !c.IsArchived).OrderBy(c => c.Id).ToList();
            var waitlistCount = await db.WaitlistEntries.CountAsync(w => w.BookId == id && w.Status == WaitlistStatus.Waiting, ct);
            var book = new BookDetailDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Author = entity.Author,
                Isbn = entity.Isbn,
                Category = entity.Category,
                CoverTheme = entity.CoverTheme,
                CoverImageUrl = entity.CoverImageUrl,
                PreviewPdfUrl = entity.PreviewPdfUrl,
                PreviewPageCount = entity.PreviewPageCount,
                ShelfName = entity.Shelf?.Name,
                ShelfId = entity.ShelfId,
                ShelfAreaCode = entity.Shelf?.AreaCode,
                Description = entity.Description,
                Publisher = entity.Publisher,
                PublishYear = entity.PublishYear,
                PageCount = entity.PageCount,
                IsArchived = entity.IsArchived,
                IsFeatured = entity.IsFeatured,
                CreatedAt = entity.CreatedAt,
                TotalCopies = activeCopies.Count,
                AvailableCopies = activeCopies.Count(c => c.Status == BookCopyStatus.Available),
                WaitlistCount = waitlistCount,
                Copies = activeCopies.Select(c => new BookCopyDto
                {
                    Id = c.Id,
                    Status = c.Status,
                    BranchId = c.BranchId,
                    BranchName = c.Branch?.Name,
                    IsArchived = c.IsArchived
                }).ToList(),
                BranchAvailability = activeCopies
                    .GroupBy(c => new { c.BranchId, BranchName = c.Branch?.Name ?? "Chưa phân chi nhánh" })
                    .Select(g => new BranchAvailabilityDto
                    {
                        BranchId = g.Key.BranchId,
                        BranchName = g.Key.BranchName,
                        TotalCopies = g.Count(),
                        AvailableCopies = g.Count(c => c.Status == BookCopyStatus.Available)
                    })
                    .ToList()
            };

            await cache.SetAsync(cacheKey, book, TimeSpan.FromSeconds(15), ct);
            return Results.Ok(book);
        })
        .WithName("GetBookById");

        return app;
    }
}
