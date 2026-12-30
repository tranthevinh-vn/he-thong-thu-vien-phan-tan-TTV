using System.Text;
using System.Text.RegularExpressions;
using Library.Contracts.Enums;
using Library.Data;

namespace Library.Tests;

public class SeedDataTests
{
    [Fact]
    public void Seed_HasExpectedCounts()
    {
        Assert.Equal(4, SeedData.Users.Length);
        Assert.Equal(7, SeedData.Shelves.Length);
        Assert.Equal(3, SeedData.Branches.Length);
        Assert.Equal(100, SeedData.Books.Length);
        Assert.Equal(300, SeedData.BookCopies.Length);
    }

    [Fact]
    public void Branches_HaveExpectedCodes()
    {
        Assert.Equal(new[] { "TT", "CS2", "CS3" }, SeedData.Branches.Select(b => b.Code).OrderBy(c => c == "TT" ? 0 : c == "CS2" ? 1 : 2));
    }

    [Fact]
    public void EveryBookHasThreeCopiesAcrossAllBranches()
    {
        var branchIds = SeedData.Branches.Select(b => b.Id).ToHashSet();

        Assert.All(SeedData.Books, book =>
        {
            var copies = SeedData.BookCopies.Where(c => c.BookId == book.Id).ToList();
            Assert.Equal(3, copies.Count);
            Assert.True(branchIds.SetEquals(copies.Select(c => c.BranchId!.Value)));
            Assert.Contains(copies, c => c.Status == BookCopyStatus.Available);
        });
    }

    [Fact]
    public void Books_HaveValidUniqueIsbnAndCoverPreviewPolicy()
    {
        var isbns = SeedData.Books.Select(b => b.Isbn).ToList();
        Assert.Equal(SeedData.Books.Length, isbns.Distinct().Count());
        Assert.All(SeedData.Books, book => Assert.True(IsValidIsbn13(book.Isbn), $"Invalid ISBN: {book.Isbn}"));

        var webRoot = Path.Combine(FindRepositoryRoot(), "src", "Library.Client.Web", "wwwroot");
        var coverUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Assert.All(SeedData.Books.Take(30), book =>
        {
            Assert.False(string.IsNullOrWhiteSpace(book.CoverImageUrl));
            Assert.StartsWith("/images/covers/", book.CoverImageUrl, StringComparison.Ordinal);
            Assert.True(coverUrls.Add(book.CoverImageUrl!), $"Duplicate cover URL: {book.CoverImageUrl}");

            Assert.False(string.IsNullOrWhiteSpace(book.PreviewPdfUrl));
            Assert.StartsWith("/previews/", book.PreviewPdfUrl, StringComparison.Ordinal);
            Assert.Equal(5, book.PreviewPageCount);

            var coverPath = Path.Combine(webRoot, book.CoverImageUrl!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            var previewPath = Path.Combine(webRoot, book.PreviewPdfUrl!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            Assert.True(File.Exists(coverPath), $"Missing cover: {coverPath}");
            Assert.True(new FileInfo(coverPath).Length > 2000, $"Cover too small: {coverPath}");
            Assert.True(File.Exists(previewPath), $"Missing preview: {previewPath}");

            var pdf = File.ReadAllBytes(previewPath);
            Assert.Equal("%PDF", Encoding.ASCII.GetString(pdf, 0, 4));
            var pageCount = Regex.Matches(Encoding.Latin1.GetString(pdf), @"/Type\s*/Page\b").Count;
            Assert.Equal(5, pageCount);
        });

        Assert.All(SeedData.Books.Skip(30), book =>
        {
            Assert.Null(book.CoverImageUrl);
            Assert.Null(book.PreviewPdfUrl);
            Assert.False(string.IsNullOrWhiteSpace(book.CoverTheme));
        });
    }

    [Fact]
    public void FeaturedBooks_AreTwelveAndCreatedAtIsOrdered()
    {
        Assert.Equal(12, SeedData.Books.Count(b => b.IsFeatured));
        Assert.All(SeedData.Books, book => Assert.NotEqual(default, book.CreatedAt));

        for (var i = 1; i < SeedData.Books.Length; i++)
        {
            Assert.True(SeedData.Books[i].CreatedAt > SeedData.Books[i - 1].CreatedAt);
        }
    }

    [Fact]
    public void EveryBookReferencesExistingShelf()
    {
        var shelfIds = SeedData.Shelves.Select(s => s.Id).ToHashSet();

        Assert.All(SeedData.Books, book =>
        {
            Assert.NotNull(book.ShelfId);
            Assert.Contains(book.ShelfId!.Value, shelfIds);
        });
    }

    [Fact]
    public void Seed_HasLibrarianAccount()
    {
        Assert.Contains(SeedData.Users, u => u.Role == "Librarian");
    }

    [Fact]
    public void EveryCopyReferencesExistingBookAndBranch()
    {
        var bookIds = SeedData.Books.Select(b => b.Id).ToHashSet();
        var branchIds = SeedData.Branches.Select(b => b.Id).ToHashSet();

        Assert.All(SeedData.BookCopies, copy =>
        {
            Assert.Contains(copy.BookId, bookIds);
            Assert.Contains(copy.BranchId!.Value, branchIds);
        });
    }

    [Fact]
    public void CopyIdsAreUnique()
    {
        var distinct = SeedData.BookCopies.Select(c => c.Id).Distinct().Count();

        Assert.Equal(SeedData.BookCopies.Length, distinct);
    }

    [Fact]
    public void Copies_HaveMostlyAvailableWithSomeBorrowedAndReserved()
    {
        Assert.Contains(SeedData.BookCopies, copy => copy.Status == BookCopyStatus.Available);
        Assert.Contains(SeedData.BookCopies, copy => copy.Status == BookCopyStatus.Borrowed);
        Assert.Contains(SeedData.BookCopies, copy => copy.Status == BookCopyStatus.Reserved);
        Assert.True(SeedData.BookCopies.Count(c => c.Status == BookCopyStatus.Available) > SeedData.BookCopies.Length / 2);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "PTUDPT-Library.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root not found.");
    }

    private static bool IsValidIsbn13(string isbn)
    {
        var digits = new string(isbn.Where(char.IsDigit).ToArray());
        if (digits.Length != 13)
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        var check = (10 - (sum % 10)) % 10;
        return check == digits[12] - '0';
    }
}
