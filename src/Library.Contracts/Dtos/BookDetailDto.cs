namespace Library.Contracts.Dtos;

public class BookDetailDto : BookDto
{
    public string Description { get; set; } = string.Empty;
    public int? PageCount { get; set; }
    public Guid? ShelfId { get; set; }
    public string? ShelfAreaCode { get; set; }
    public int WaitlistCount { get; set; }
    public List<BookCopyDto> Copies { get; set; } = new();
    public List<BranchAvailabilityDto> BranchAvailability { get; set; } = new();
}