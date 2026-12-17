using Library.Contracts.Dtos;

namespace Library.Client.Web.Services;

public sealed record ReservationActionResult(ReservationDto? Reservation, string? Error)
{
    public bool Success => Reservation is not null;
}
