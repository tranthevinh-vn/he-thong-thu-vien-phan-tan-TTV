using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class AdminDashboardViewModel
{
    public ReservationStatisticsDto Statistics { get; set; } = new();
    public List<ReservationDto> Reservations { get; set; } = new();
    public string? Status { get; set; }
    public string? Error { get; set; }
    public int TotalBooks { get; set; }
    public int TotalUsers { get; set; }
    public int TotalShelves { get; set; }
}
