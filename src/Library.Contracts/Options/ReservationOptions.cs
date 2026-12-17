namespace Library.Contracts.Options;

public class ReservationOptions
{
    public int HoldHours { get; set; } = 48;
    public int ExpiryCheckMinutes { get; set; } = 5;
    public int LoanDays { get; set; } = 14;
}
