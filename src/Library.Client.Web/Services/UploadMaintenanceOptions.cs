namespace Library.Client.Web.Services;

public sealed class UploadMaintenanceOptions
{
    public bool Enabled { get; set; } = true;
    public int IntervalMinutes { get; set; } = 60;
    public int StartupDelaySeconds { get; set; } = 30;
    public int OrphanRetentionHours { get; set; } = 24;
}
