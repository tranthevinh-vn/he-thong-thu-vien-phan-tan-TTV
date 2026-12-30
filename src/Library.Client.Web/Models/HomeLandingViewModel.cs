namespace Library.Client.Web.Models;

public class HomeLandingViewModel
{
    public List<BookCardViewModel> FeaturedBooks { get; set; } = new();
    public List<ThematicShelfViewModel> Shelves { get; set; } = new();
    public bool IsFallback { get; set; }
    public int TotalTitles { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalShelves { get; set; }
    public string OpeningHours { get; set; } = "07:30–17:30";
    public string OpeningDays { get; set; } = "Thứ 2 – Thứ 7";
}
