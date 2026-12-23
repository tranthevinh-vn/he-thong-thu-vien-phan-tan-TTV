namespace Library.Contracts.Dtos;

public class ReservationStatisticsDto
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Reserved { get; set; }
    public int Rejected { get; set; }
    public int Borrowed { get; set; }
    public int Returned { get; set; }
    public int Cancelled { get; set; }
    public int Waitlisted { get; set; }
    public int TodayCreated { get; set; }
}