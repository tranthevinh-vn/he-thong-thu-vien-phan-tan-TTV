namespace Library.Client.Web.Models;

public class HomeLandingViewModel
{
    public List<BookCardViewModel> FeaturedBooks { get; set; } = new();
    public List<ThematicShelfViewModel> Shelves { get; set; } = new();
    public bool IsFallback { get; set; }

    public int TotalTitles => FeaturedBooks.Count;
    public int TotalShelves => Shelves.Count;
}
