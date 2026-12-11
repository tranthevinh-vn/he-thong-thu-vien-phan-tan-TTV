namespace Library.Contracts.Dtos;

public class ShelfDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string Animal { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsRestocking { get; set; }
    public int BookCount { get; set; }
}
