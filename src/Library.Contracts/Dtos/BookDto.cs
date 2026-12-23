namespace Library.Contracts.Dtos;

public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string CoverTheme { get; set; } = "tech";
    public string? CoverImageUrl { get; set; }
    public string? PreviewPdfUrl { get; set; }
    public int PreviewPageCount { get; set; }
    public string? ShelfName { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public bool IsArchived { get; set; }
}