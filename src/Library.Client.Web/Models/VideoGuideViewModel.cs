namespace Library.Client.Web.Models;

public class VideoGuideViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    // Khoá theme dựng thumbnail bằng gradient/CSS.
    public string Thumbnail { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    // "workflow" hoặc "review".
    public string Tab { get; set; } = string.Empty;
}
