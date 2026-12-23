using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class BooksIndexViewModel
{
    public PagedResult<BookDto> Result { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public List<ShelfDto> Shelves { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = new();
    public string? Query { get; set; }
    public string? Category { get; set; }
    public Guid? ShelfId { get; set; }
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }
    public Guid? BranchId { get; set; }
    public string? Sort { get; set; }
    public bool AvailableOnly { get; set; }
}
