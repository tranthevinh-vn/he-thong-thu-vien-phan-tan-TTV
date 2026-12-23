namespace Library.Data.Entities;

public class WaitlistEntry
{
    public Guid Id { get; set; }
    public Guid ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid BookId { get; set; }
    public Book Book { get; set; } = null!;
    public Guid? BranchId { get; set; }
    public Branch? Branch { get; set; }
    public Library.Contracts.Enums.WaitlistStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? OfferedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}