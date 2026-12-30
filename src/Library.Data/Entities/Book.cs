using Library.Contracts.Enums;

namespace Library.Data.Entities;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CoverTheme { get; set; } = "tech";
    public string? CoverImageUrl { get; set; }
    public string? PreviewPdfUrl { get; set; }
    public int PreviewPageCount { get; set; } = 5;
    public string Publisher { get; set; } = string.Empty;
    public int? PublishYear { get; set; }
    public int? PageCount { get; set; }
    public Guid? ShelfId { get; set; }
    public Shelf? Shelf { get; set; }
    public bool IsArchived { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<WaitlistEntry> WaitlistEntries { get; set; } = new List<WaitlistEntry>();
}