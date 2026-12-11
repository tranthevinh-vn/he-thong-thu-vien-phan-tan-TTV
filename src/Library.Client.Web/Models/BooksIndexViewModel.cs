using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class BooksIndexViewModel
{
    public PagedResult<BookDto> Result { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public List<ShelfDto> Shelves { get; set; } = new();
    public string? Query { get; set; }
    public string? Category { get; set; }
    public Guid? ShelfId { get; set; }
    public bool AvailableOnly { get; set; }
}
