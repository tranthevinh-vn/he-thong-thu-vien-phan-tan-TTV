namespace Library.Client.Web.Models;

public class ThematicShelfViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Khoá loài vật cho SVG minh hoạ: deer, cat, fox, dolphin, bear, lizard, mouse.
    public string Animal { get; set; } = string.Empty;

    public bool IsRestocking { get; set; }
}
