using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class ShelfDetailsViewModel
{
    public ShelfDto Shelf { get; set; } = new();
    public PagedResult<BookDto> Books { get; set; } = new();
}
