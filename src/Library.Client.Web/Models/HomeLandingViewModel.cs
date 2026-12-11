namespace Library.Client.Web.Models;

public class HomeLandingViewModel
{
    public List<BookCardViewModel> FeaturedBooks { get; set; } = new();
    public List<ThematicShelfViewModel> Shelves { get; set; } = new();
    public List<VideoGuideViewModel> WorkflowVideos { get; set; } = new();
    public List<VideoGuideViewModel> ReviewVideos { get; set; } = new();

    public int TotalTitles => FeaturedBooks.Count;
    public int TotalShelves => Shelves.Count;
}
