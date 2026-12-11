using Library.Contracts.Dtos;

namespace Library.Client.Web.Models;

public class ReservationsIndexViewModel
{
    public string? Status { get; set; }
    public List<ReservationDto> Reservations { get; set; } = new();
}
