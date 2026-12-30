using Library.Contracts.Enums;

namespace Library.Contracts.Dtos;

public class BookUpsertRequest
{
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
    public bool IsFeatured { get; set; }
}

public class BookCopyUpsertRequest
{
    public Guid BookId { get; set; }
    public Guid? BranchId { get; set; }
    public string? Status { get; set; }
}

public class ShelfUpsertRequest
{
    public string Name { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string Animal { get; set; } = "deer";
    public string Description { get; set; } = string.Empty;
    public bool IsRestocking { get; set; }
}

public class ImportResultDto
{
    public int Imported { get; set; }
    public int Updated { get; set; }
    public int Skipped { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class AdminBookCopyDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public BookCopyStatus Status { get; set; }
    public bool IsArchived { get; set; }
}
