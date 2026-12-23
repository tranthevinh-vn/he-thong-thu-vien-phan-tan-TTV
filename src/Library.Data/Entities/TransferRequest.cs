namespace Library.Data.Entities;

public class TransferRequest
{
    public Guid Id { get; set; }
    public Guid BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;
    public Guid FromBranchId { get; set; }
    public Branch FromBranch { get; set; } = null!;
    public Guid ToBranchId { get; set; }
    public Branch ToBranch { get; set; } = null!;
    public Guid RequestedByUserId { get; set; }
    public User RequestedByUser { get; set; } = null!;
    public Guid? ProcessedByUserId { get; set; }
    public User? ProcessedByUser { get; set; }
    public Library.Contracts.Enums.TransferStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}