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
        Assert.Equal(30, SeedData.Books.Length);
        Assert.Equal(90, SeedData.BookCopies.Length);
    }

    [Fact]
    public void EveryBookHasThreeCopies()
    {
        Assert.All(SeedData.Books, book =>
            Assert.Equal(3, SeedData.BookCopies.Count(c => c.BookId == book.Id)));
    }

    [Fact]
    public void Books_HaveValidUniqueIsbnAndCoverPreviewAssets()
    {
        var isbns = SeedData.Books.Select(b => b.Isbn).ToList();
        Assert.Equal(SeedData.Books.Length, isbns.Distinct().Count());
        Assert.All(SeedData.Books, book => Assert.True(IsValidIsbn13(book.Isbn), $"Invalid ISBN: {book.Isbn}"));

        var webRoot = Path.Combine(FindRepositoryRoot(), "src", "Library.Client.Web", "wwwroot");
        var coverUrls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Assert.All(SeedData.Books, book =>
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
    public void EveryCopyReferencesExistingBook()
    {
        var bookIds = SeedData.Books.Select(b => b.Id).ToHashSet();

        Assert.All(SeedData.BookCopies, copy => Assert.Contains(copy.BookId, bookIds));
    }

    [Fact]
    public void CopyIdsAreUnique()
    {
        var distinct = SeedData.BookCopies.Select(c => c.Id).Distinct().Count();

        Assert.Equal(SeedData.BookCopies.Length, distinct);
    }

    [Fact]
    public void AllCopiesStartAvailable()
    {
        Assert.All(SeedData.BookCopies, copy => Assert.Equal(BookCopyStatus.Available, copy.Status));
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
