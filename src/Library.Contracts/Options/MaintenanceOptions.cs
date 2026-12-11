namespace Library.Contracts.Options;

public class MaintenanceOptions
{
    public int IntervalMinutes { get; set; } = 60;
    public int RetentionDays { get; set; } = 7;
}
