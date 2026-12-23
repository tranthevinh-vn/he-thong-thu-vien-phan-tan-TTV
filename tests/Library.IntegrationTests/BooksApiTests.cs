using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Contracts.Dtos;

namespace Library.IntegrationTests;

[Collection("api")]
public sealed class BooksApiTests : IClassFixture<LibraryApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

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
        Assert.All(byShelf.Items, b =>
        {
            Assert.Equal(shelf.Name, b.ShelfName);
            Assert.False(string.IsNullOrWhiteSpace(b.CoverImageUrl));
            Assert.False(string.IsNullOrWhiteSpace(b.PreviewPdfUrl));
            Assert.Equal(5, b.PreviewPageCount);
        });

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

    [IntegrationFact]
    public async Task BookDetail_IncludesCoverAndPublicPreviewMetadata()
    {
        var client = _factory.CreateClient();
        var bookId = Guid.Parse("22222222-2222-2222-2222-222222222201");

        var detail = await client.GetFromJsonAsync<BookDetailDto>($"/books/{bookId}", JsonOptions);

        Assert.NotNull(detail);
        Assert.Equal("Chí Phèo", detail!.Title);
        Assert.Equal("/images/covers/chi-pheo.jpg", detail.CoverImageUrl);
        Assert.Equal("/previews/chi-pheo.pdf", detail.PreviewPdfUrl);
        Assert.Equal(5, detail.PreviewPageCount);
        Assert.Equal(3, detail.TotalCopies);
    }
}

