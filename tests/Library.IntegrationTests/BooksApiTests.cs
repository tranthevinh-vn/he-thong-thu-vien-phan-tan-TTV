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
            if (b.CoverImageUrl is not null)
            {
                Assert.False(string.IsNullOrWhiteSpace(b.PreviewPdfUrl));
                Assert.Equal(5, b.PreviewPageCount);
            }
            else
            {
                Assert.False(string.IsNullOrWhiteSpace(b.CoverTheme));
            }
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

    [IntegrationFact]
    public async Task Books_FeaturedOnly_ReturnsFeaturedBooks()
    {
        var client = _factory.CreateClient();

        var featured = await client.GetFromJsonAsync<PagedResult<BookDto>>("/books?featuredOnly=true&pageSize=50");

        Assert.NotNull(featured);
        Assert.Equal(12, featured!.Items.Count);
        Assert.All(featured.Items, b => Assert.True(b.IsFeatured));
    }

    [IntegrationFact]
    public async Task Books_SortByNewest_OrdersByCreatedAtDescending()
    {
        var client = _factory.CreateClient();

        var newest = await client.GetFromJsonAsync<PagedResult<BookDto>>("/books?sort=newest&pageSize=100");

        Assert.NotNull(newest);
        Assert.NotEmpty(newest!.Items);
        for (var i = 1; i < newest.Items.Count; i++)
        {
            Assert.True(newest.Items[i - 1].CreatedAt >= newest.Items[i].CreatedAt);
        }
    }

    [IntegrationFact]
    public async Task Books_SortByYear_SupportsDescAscAndLegacyAlias()
    {
        var client = _factory.CreateClient();

        var yearDesc = await client.GetFromJsonAsync<PagedResult<BookDto>>("/books?sort=year_desc&pageSize=100");
        var yearAlias = await client.GetFromJsonAsync<PagedResult<BookDto>>("/books?sort=year&pageSize=100");
        var yearAsc = await client.GetFromJsonAsync<PagedResult<BookDto>>("/books?sort=year_asc&pageSize=100");

        Assert.NotNull(yearDesc);
        Assert.NotNull(yearAlias);
        Assert.NotNull(yearAsc);
        Assert.Equal(yearDesc!.Items.Select(b => b.Id), yearAlias!.Items.Select(b => b.Id));
        Assert.True(yearDesc.Items[0].PublishYear >= yearDesc.Items[^1].PublishYear);
        Assert.True(yearAsc!.Items[0].PublishYear <= yearAsc.Items[^1].PublishYear);
    }

    [IntegrationFact]
    public async Task PublicStatistics_ReturnsExpandedCatalogCounts()
    {
        var client = _factory.CreateClient();

        var stats = await client.GetFromJsonAsync<PublicStatisticsDto>("/statistics/public");

        Assert.NotNull(stats);
        Assert.Equal(100, stats!.TotalTitles);
        Assert.Equal(300, stats.TotalCopies);
        Assert.Equal(7, stats.TotalShelves);
        Assert.InRange(stats.AvailableCopies, 1, 300);
    }
}

