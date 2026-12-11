using System.Net.Http.Json;
using Library.Contracts.Dtos;

namespace Library.IntegrationTests;

public sealed class BooksApiTests : IClassFixture<LibraryApiFactory>
{
    private readonly LibraryApiFactory _factory;

    public BooksApiTests(LibraryApiFactory factory)
    {
        _factory = factory;
    }

    [IntegrationFact]
    public async Task Root_ReturnsCorrelationIdHeader()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.Contains("X-Correlation-Id"));
    }

    [IntegrationFact]
    public async Task Shelves_ReturnsSeededShelves()
    {
        var client = _factory.CreateClient();

        var shelves = await client.GetFromJsonAsync<List<ShelfDto>>("/shelves");

        Assert.NotNull(shelves);
        Assert.Equal(7, shelves!.Count);
        Assert.All(shelves, s => Assert.False(string.IsNullOrWhiteSpace(s.Name)));
    }

    [IntegrationFact]
    public async Task Books_FilterByCategoryAvailableAndShelf()
    {
        var client = _factory.CreateClient();
        var shelves = await client.GetFromJsonAsync<List<ShelfDto>>("/shelves");
        var shelf = Assert.Single(shelves!, s => s.Name == "STEM & Sáng tạo");

        var byShelf = await client.GetFromJsonAsync<PagedResult<BookDto>>(
            $"/books?shelfId={shelf.Id}&pageSize=50");

        Assert.NotNull(byShelf);
        Assert.NotEmpty(byShelf!.Items);
        Assert.All(byShelf.Items, b => Assert.Equal(shelf.Name, b.ShelfName));

        var category = Uri.EscapeDataString("Công nghệ thông tin");
        var available = await client.GetFromJsonAsync<PagedResult<BookDto>>(
            $"/books?category={category}&availableOnly=true&pageSize=50");

        Assert.NotNull(available);
        Assert.All(available!.Items, b =>
        {
            Assert.Equal("Công nghệ thông tin", b.Category);
            Assert.True(b.AvailableCopies > 0);
            Assert.False(string.IsNullOrWhiteSpace(b.CoverTheme));
        });

        var categories = await client.GetFromJsonAsync<List<string>>("/books/categories");
        Assert.NotNull(categories);
        Assert.Contains("Công nghệ thông tin", categories!);
    }
}
