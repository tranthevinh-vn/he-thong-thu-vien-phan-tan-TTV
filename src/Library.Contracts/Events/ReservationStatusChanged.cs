namespace Library.Contracts.Events;

public class ReservationStatusChanged
{
    public Guid MessageId { get; set; }
    public Guid ReservationId { get; set; }
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
