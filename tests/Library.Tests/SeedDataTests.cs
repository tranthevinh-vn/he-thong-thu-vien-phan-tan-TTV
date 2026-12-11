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
        Assert.Equal(10, SeedData.Books.Length);
        Assert.Equal(20, SeedData.BookCopies.Length);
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
}
