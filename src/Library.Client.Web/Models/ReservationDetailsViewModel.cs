using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class ReservationDetailsViewModel
{
    public ReservationDto Reservation { get; set; } = new();
    public List<AuditLogDto> AuditLogs { get; set; } = new();
    public bool CanRenew { get; set; }
}
