namespace Library.Contracts.Dtos;

public class BookDetailDto : BookDto
{
    public string Description { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public int? PublishYear { get; set; }
    public int? PageCount { get; set; }
    public Guid? ShelfId { get; set; }
    public string? ShelfAreaCode { get; set; }
    public List<BookCopyDto> Copies { get; set; } = new();
}
