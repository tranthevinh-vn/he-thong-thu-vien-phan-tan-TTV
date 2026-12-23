using Library.Contracts.Enums;

namespace Library.Contracts.Dtos;

public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? UserEmail { get; set; }
    public Guid? BranchId { get; set; }
    public string? BranchName { get; set; }
    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public DateTime? BorrowedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? RejectReason { get; set; }
    public int RenewCount { get; set; }
    public DateTime? RenewedAt { get; set; }
    public int? WaitlistPosition { get; set; }
}