namespace Library.Client.Web.Models;

using Library.Contracts.Dtos;

public class BookCardViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;

    // Khoá theme để dựng bìa gradient/CSS khi chưa có hoặc không tải được ảnh bìa thật.
    public string CoverImage { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }

    public string Category { get; set; } = string.Empty;
    public string ShelfLocation { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int BorrowCount { get; set; }
    public DateTime? ExpectedReturnDate { get; set; }

    public bool IsAvailable => AvailableCopies > 0;
    public bool IsHot => BorrowCount >= 100;

    public static BookCardViewModel FromDto(BookDto book) => new()
    {
        Id = book.Id.ToString(),
        Title = book.Title,
        Author = book.Author,
        CoverImage = string.IsNullOrWhiteSpace(book.CoverTheme) ? "tech" : book.CoverTheme,
        CoverImageUrl = string.IsNullOrWhiteSpace(book.CoverImageUrl) ? null : book.CoverImageUrl,
        Category = book.Category,
        ShelfLocation = string.IsNullOrWhiteSpace(book.ShelfName) ? "Chưa xếp kệ" : book.ShelfName,
        TotalCopies = book.TotalCopies,
        AvailableCopies = book.AvailableCopies
    };
}
