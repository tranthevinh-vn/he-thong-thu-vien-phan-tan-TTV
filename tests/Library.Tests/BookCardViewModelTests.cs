using Library.Client.Web.Models;
using Library.Contracts.Dtos;

namespace Library.Tests;

public class BookCardViewModelTests
{
    [Fact]
    public void FromDto_MapsFieldsAndAvailability()
    {
        var book = new BookDto
        {
            Id = Guid.NewGuid(),
            Title = "Distributed Systems",
            Author = "Tanenbaum",
            Category = "Network",
            CoverTheme = "network",
            CoverImageUrl = "/images/covers/test.jpg",
            ShelfName = "Kệ STEM",
            TotalCopies = 3,
            AvailableCopies = 2
        };

        var card = BookCardViewModel.FromDto(book);

        Assert.Equal(book.Id.ToString(), card.Id);
        Assert.Equal(book.Title, card.Title);
        Assert.Equal("network", card.CoverImage);
        Assert.Equal("/images/covers/test.jpg", card.CoverImageUrl);
        Assert.Equal("Kệ STEM", card.ShelfLocation);
        Assert.True(card.IsAvailable);
        Assert.True(card.HasCoverImage);
    }

    [Fact]
    public void FromDto_UsesFallbacks_WhenOptionalFieldsMissing()
    {
        var card = BookCardViewModel.FromDto(new BookDto
        {
            Title = "Unknown",
            CoverTheme = "",
            ShelfName = null,
            AvailableCopies = 0
        });

        Assert.Equal("tech", card.CoverImage);
        Assert.Null(card.CoverImageUrl);
        Assert.Equal("Chưa xếp tủ", card.ShelfLocation);
        Assert.False(card.IsAvailable);
        Assert.False(card.HasCoverImage);
    }
}
