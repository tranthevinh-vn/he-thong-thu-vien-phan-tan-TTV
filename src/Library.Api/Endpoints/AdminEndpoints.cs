using Library.Api.Security;
using System.Text;
using Library.Api.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Contracts.Options;
using Library.Data;
using Library.Data.Entities;
using Library.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Library.Api.Endpoints;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin").WithTags("Admin");

        group.MapPost("/books", async (BookUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var error = ValidateBook(request);
            if (error is not null) return Results.BadRequest(new { error });

            var isbn = request.Isbn.Trim();
            if (await db.Books.AnyAsync(b => b.Isbn == isbn, ct))
            {
                return Results.Conflict(new { error = "ISBN Ä‘Ã£ tá»“n táº¡i." });
            }

            var book = new Book { Id = Guid.NewGuid(), CreatedAt = DateTime.UtcNow };
            ApplyBook(book, request);
            db.Books.Add(book);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Created($"/books/{book.Id}", new { book.Id });
        })
        .WithName("AdminCreateBook")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPut("/books/{id:guid}", async (Guid id, BookUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (book is null) return Results.NotFound();

            var error = ValidateBook(request);
            if (error is not null) return Results.BadRequest(new { error });

            var isbn = request.Isbn.Trim();
            if (await db.Books.AnyAsync(b => b.Id != id && b.Isbn == isbn, ct))
            {
                return Results.Conflict(new { error = "ISBN Ä‘Ã£ tá»“n táº¡i." });
            }

            ApplyBook(book, request);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { book.Id });
        })
        .WithName("AdminUpdateBook")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/books/{id:guid}/archive", async (Guid id, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (book is null) return Results.NotFound();
            book.IsArchived = true;
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { book.Id, book.IsArchived });
        })
        .WithName("AdminArchiveBook")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/books/{id:guid}/restore", async (Guid id, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
            if (book is null) return Results.NotFound();
            book.IsArchived = false;
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { book.Id, book.IsArchived });
        })
        .WithName("AdminRestoreBook")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapGet("/copies", async (Guid? bookId, Guid? branchId, bool? includeArchived, LibraryDbContext db, CancellationToken ct) =>
        {
            var query = db.BookCopies.AsNoTracking()
                .Include(c => c.Book)
                .Include(c => c.Branch)
                .AsQueryable();
            if (bookId is not null) query = query.Where(c => c.BookId == bookId);
            if (branchId is not null) query = query.Where(c => c.BranchId == branchId);
            if (includeArchived != true) query = query.Where(c => !c.IsArchived);
            var items = await query.OrderBy(c => c.Book.Title).ThenBy(c => c.Id).Take(500).Select(c => new AdminBookCopyDto
            {
                Id = c.Id,
                BookId = c.BookId,
                BookTitle = c.Book.Title,
                BranchId = c.BranchId,
                BranchName = c.Branch != null ? c.Branch.Name : null,
                Status = c.Status,
                IsArchived = c.IsArchived
            }).ToListAsync(ct);
            return Results.Ok(items);
        })
        .WithName("AdminGetCopies");

        group.MapPost("/copies", async (BookCopyUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, IOptions<ReservationOptions> options, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            if (!await db.Books.AnyAsync(b => b.Id == request.BookId, ct))
            {
                return Results.BadRequest(new { error = "SÃ¡ch khÃ´ng tá»“n táº¡i." });
            }

            if (request.BranchId is not null && !await db.Branches.AnyAsync(b => b.Id == request.BranchId, ct))
            {
                return Results.BadRequest(new { error = "Chi nhÃ¡nh khÃ´ng tá»“n táº¡i." });
            }

            var status = BookCopyStatus.Available;
            if (!string.IsNullOrWhiteSpace(request.Status) && !Enum.TryParse(request.Status, true, out status))
            {
                return Results.BadRequest(new { error = "Tráº¡ng thÃ¡i báº£n sÃ¡ch khÃ´ng há»£p lá»‡." });
            }

            var copy = new BookCopy
            {
                Id = Guid.NewGuid(),
                BookId = request.BookId,
                BranchId = request.BranchId,
                Status = status
            };
            db.BookCopies.Add(copy);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);

            if (status == BookCopyStatus.Available)
            {
                try
                {
                    await WaitlistAllocator.TryAllocateNextAsync(db, copy.BookId, DateTime.UtcNow, Guid.NewGuid().ToString("N"), options.Value.HoldHours, ct);
                }
                catch (DbUpdateConcurrencyException)
                {
                }
            }

            return Results.Created($"/admin/copies/{copy.Id}", new { copy.Id });
        })
        .WithName("AdminCreateCopy")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPut("/copies/{id:guid}", async (Guid id, BookCopyUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var copy = await db.BookCopies.FirstOrDefaultAsync(c => c.Id == id, ct);
            if (copy is null) return Results.NotFound();

            if (request.BranchId is not null && !await db.Branches.AnyAsync(b => b.Id == request.BranchId, ct))
            {
                return Results.BadRequest(new { error = "Chi nhÃ¡nh khÃ´ng tá»“n táº¡i." });
            }

            if (!string.IsNullOrWhiteSpace(request.Status) && !Enum.TryParse<BookCopyStatus>(request.Status, true, out var status))
            {
                return Results.BadRequest(new { error = "Tráº¡ng thÃ¡i báº£n sÃ¡ch khÃ´ng há»£p lá»‡." });
            }
            else if (!string.IsNullOrWhiteSpace(request.Status))
            {
                Enum.TryParse(request.Status, true, out BookCopyStatus parsed);
                copy.Status = parsed;
            }

            copy.BranchId = request.BranchId;
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { copy.Id });
        })
        .WithName("AdminUpdateCopy")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/copies/{id:guid}/archive", (Guid id, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
            SetCopyArchivedAsync(id, true, db, cache, http, ct))
        .WithName("AdminArchiveCopy")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/copies/{id:guid}/restore", (Guid id, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
            SetCopyArchivedAsync(id, false, db, cache, http, ct))
        .WithName("AdminRestoreCopy")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/shelves", async (ShelfUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.AreaCode))
            {
                return Results.BadRequest(new { error = "TÃªn ká»‡ vÃ  mÃ£ khu vá»±c lÃ  báº¯t buá»™c." });
            }

            var shelf = new Shelf { Id = Guid.NewGuid() };
            ApplyShelf(shelf, request);
            db.Shelves.Add(shelf);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Created($"/shelves/{shelf.Id}", new { shelf.Id });
        })
        .WithName("AdminCreateShelf")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPut("/shelves/{id:guid}", async (Guid id, ShelfUpsertRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;
            var shelf = await db.Shelves.FirstOrDefaultAsync(s => s.Id == id, ct);
            if (shelf is null) return Results.NotFound();
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.AreaCode))
            {
                return Results.BadRequest(new { error = "TÃªn ká»‡ vÃ  mÃ£ khu vá»±c lÃ  báº¯t buá»™c." });
            }

            ApplyShelf(shelf, request);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { shelf.Id });
        })
        .WithName("AdminUpdateShelf")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapDelete("/shelves/{id:guid}", async (Guid id, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;
            var shelf = await db.Shelves.FirstOrDefaultAsync(s => s.Id == id, ct);
            if (shelf is null) return Results.NotFound();
            if (await db.Books.AnyAsync(b => b.ShelfId == id, ct))
            {
                return Results.Conflict(new { error = "KhÃ´ng thá»ƒ xÃ³a ká»‡ sÃ¡ch Ä‘ang cÃ³ Ä‘áº§u sÃ¡ch." });
            }

            db.Shelves.Remove(shelf);
            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(new { deleted = true });
        })
        .WithName("AdminDeleteShelf")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapGet("/books/export", async (LibraryDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            var books = await db.Books.AsNoTracking().Include(b => b.Shelf).OrderBy(b => b.Title).ToListAsync(ct);
            var sb = new StringBuilder();
            sb.AppendLine("Title,Author,Isbn,Category,Publisher,PublishYear,PageCount,CoverTheme,Description,ShelfName,CoverImageUrl");
            foreach (var b in books)
            {
                sb.AppendLine(string.Join(",",
                    Csv(b.Title), Csv(b.Author), Csv(b.Isbn), Csv(b.Category), Csv(b.Publisher),
                    b.PublishYear?.ToString() ?? string.Empty, b.PageCount?.ToString() ?? string.Empty,
                    Csv(b.CoverTheme), Csv(b.Description), Csv(b.Shelf?.Name ?? string.Empty), Csv(b.CoverImageUrl ?? string.Empty)));
            }

            return Results.Text(sb.ToString(), "text/csv; charset=utf-8");
        })
        .WithName("AdminExportBooks")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        group.MapPost("/books/import", async (HttpRequest request, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct) =>
        {
            var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
            if (auth is not null) return auth;

            using var reader = new StreamReader(request.Body, Encoding.UTF8);
            var content = await reader.ReadToEndAsync(ct);
            var rows = ParseCsv(content);
            var result = new ImportResultDto();
            if (rows.Count <= 1)
            {
                result.Errors.Add("Tá»‡p CSV khÃ´ng cÃ³ dá»¯ liá»‡u.");
                return Results.Ok(result);
            }

            var header = rows[0].Select(h => h.Trim().ToLowerInvariant()).ToList();
            int Col(string name) => header.IndexOf(name);
            var shelfMap = await db.Shelves.AsNoTracking().ToDictionaryAsync(s => s.Name.ToLower(), s => s.Id, ct);

            for (var i = 1; i < rows.Count; i++)
            {
                var row = rows[i];
                string Get(string name)
                {
                    var idx = Col(name);
                    return idx >= 0 && idx < row.Count ? row[idx].Trim() : string.Empty;
                }

                var title = Get("title");
                var author = Get("author");
                var isbn = Get("isbn");
                var category = Get("category");
                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn) || string.IsNullOrWhiteSpace(category))
                {
                    result.Skipped++;
                    result.Errors.Add($"DÃ²ng {i + 1}: thiáº¿u Title/Author/Isbn/Category.");
                    continue;
                }

                int? year = int.TryParse(Get("publishyear"), out var y) ? y : null;
                int? pages = int.TryParse(Get("pagecount"), out var p) ? p : null;
                var shelfName = Get("shelfname");
                Guid? shelfId = null;
                if (!string.IsNullOrWhiteSpace(shelfName) && shelfMap.TryGetValue(shelfName.ToLower(), out var sid))
                {
                    shelfId = sid;
                }

                var existing = await db.Books.FirstOrDefaultAsync(b => b.Isbn == isbn, ct);
                if (existing is null)
                {
                    db.Books.Add(new Book
                    {
                        Id = Guid.NewGuid(),
                        CreatedAt = DateTime.UtcNow,
                        Title = title,
                        Author = author,
                        Isbn = isbn,
                        Category = category,
                        Publisher = Get("publisher"),
                        PublishYear = year,
                        PageCount = pages,
                        CoverTheme = string.IsNullOrWhiteSpace(Get("covertheme")) ? "tech" : Get("covertheme"),
                        Description = Get("description"),
                        ShelfId = shelfId,
                        CoverImageUrl = string.IsNullOrWhiteSpace(Get("coverimageurl")) ? null : Get("coverimageurl")
                    });
                    result.Imported++;
                }
                else
                {
                    existing.Title = title;
                    existing.Author = author;
                    existing.Category = category;
                    existing.Publisher = Get("publisher");
                    existing.PublishYear = year;
                    existing.PageCount = pages;
                    existing.CoverTheme = string.IsNullOrWhiteSpace(Get("covertheme")) ? existing.CoverTheme : Get("covertheme");
                    existing.Description = Get("description");
                    existing.ShelfId = shelfId;
                    existing.CoverImageUrl = string.IsNullOrWhiteSpace(Get("coverimageurl")) ? existing.CoverImageUrl : Get("coverimageurl");
                    result.Updated++;
                }
            }

            await db.SaveChangesAsync(ct);
            await InvalidateAsync(cache, ct);
            return Results.Ok(result);
        })
        .WithName("AdminImportBooks")
        .AddEndpointFilter<ApiKeyEndpointFilter>();

        return app;
    }

    private static async Task<IResult> SetCopyArchivedAsync(Guid id, bool archived, LibraryDbContext db, ICacheService cache, HttpContext http, CancellationToken ct)
    {
        var auth = await BranchesEndpoints.RequireLibrarianAsync(http, db, ct);
        if (auth is not null) return auth;

        var copy = await db.BookCopies.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (copy is null) return Results.NotFound();

        if (archived && copy.Status is not (BookCopyStatus.Available or BookCopyStatus.Lost))
        {
            return Results.Conflict(new { error = "KhÃ´ng thá»ƒ áº©n báº£n sÃ¡ch Ä‘ang Ä‘Æ°á»£c giá»¯, Ä‘ang mÆ°á»£n hoáº·c Ä‘ang luÃ¢n chuyá»ƒn." });
        }

        copy.IsArchived = archived;
        await db.SaveChangesAsync(ct);
        await InvalidateAsync(cache, ct);
        return Results.Ok(new { copy.Id, copy.IsArchived });
    }

    private static string? ValidateBook(BookUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Author)
            || string.IsNullOrWhiteSpace(request.Isbn) || string.IsNullOrWhiteSpace(request.Category))
        {
            return "TÃªn sÃ¡ch, tÃ¡c giáº£, ISBN vÃ  thá»ƒ loáº¡i lÃ  báº¯t buá»™c.";
        }

        return null;
    }

    private static void ApplyBook(Book book, BookUpsertRequest request)
    {
        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Isbn = request.Isbn.Trim();
        book.Category = request.Category.Trim();
        book.Description = request.Description?.Trim() ?? string.Empty;
        book.CoverTheme = string.IsNullOrWhiteSpace(request.CoverTheme) ? "tech" : request.CoverTheme.Trim();
        book.CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim();
        book.PreviewPdfUrl = string.IsNullOrWhiteSpace(request.PreviewPdfUrl) ? null : request.PreviewPdfUrl.Trim();
        book.PreviewPageCount = Math.Max(1, request.PreviewPageCount);
        book.Publisher = request.Publisher?.Trim() ?? string.Empty;
        book.PublishYear = request.PublishYear;
        book.PageCount = request.PageCount;
        book.ShelfId = request.ShelfId;
        book.IsFeatured = request.IsFeatured;
    }

    private static void ApplyShelf(Shelf shelf, ShelfUpsertRequest request)
    {
        shelf.Name = request.Name.Trim();
        shelf.AreaCode = request.AreaCode.Trim();
        shelf.Animal = string.IsNullOrWhiteSpace(request.Animal) ? "deer" : request.Animal.Trim();
        shelf.Description = request.Description?.Trim() ?? string.Empty;
        shelf.IsRestocking = request.IsRestocking;
    }

    private static async Task InvalidateAsync(ICacheService cache, CancellationToken ct)
    {
        await cache.RemoveByPrefixAsync("books:", ct);
        await cache.RemoveByPrefixAsync("shelves:", ct);
    }

    private static string Csv(string value)
    {
        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        return value;
    }

    private static List<List<string>> ParseCsv(string content)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        for (var i = 0; i < content.Length; i++)
        {
            var ch = content[i];
            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(ch);
                }
            }
            else if (ch == '"')
            {
                inQuotes = true;
            }
            else if (ch == ',')
            {
                row.Add(field.ToString());
                field.Clear();
            }
            else if (ch == '\n')
            {
                row.Add(field.ToString().TrimEnd('\r'));
                field.Clear();
                if (row.Any(v => !string.IsNullOrWhiteSpace(v)))
                {
                    rows.Add(row);
                }
                row = new List<string>();
            }
            else
            {
                field.Append(ch);
            }
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString().TrimEnd('\r'));
            if (row.Any(v => !string.IsNullOrWhiteSpace(v)))
            {
                rows.Add(row);
            }
        }

        return rows;
    }
}
