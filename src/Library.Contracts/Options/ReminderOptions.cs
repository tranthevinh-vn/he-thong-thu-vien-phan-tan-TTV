namespace Library.Contracts.Options;

public class ReminderOptions
{
    public bool Enabled { get; set; } = true;
    public int CheckMinutes { get; set; } = 5;
    public int DueSoonHours { get; set; } = 48;
    public int RenewalDays { get; set; } = 14;
    public int MaxRenewals { get; set; } = 1;
}