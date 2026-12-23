using Library.Contracts.Enums;

namespace Library.Contracts.Dtos;

public class TransferDto
{
    public Guid Id { get; set; }
    public Guid BookCopyId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public Guid FromBranchId { get; set; }
    public string FromBranchName { get; set; } = string.Empty;
    public Guid ToBranchId { get; set; }
    public string ToBranchName { get; set; } = string.Empty;
    public string? RequestedByName { get; set; }
    public TransferStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

public class CreateTransferRequest
{
    public Guid BookCopyId { get; set; }
    public Guid ToBranchId { get; set; }
    public string? Note { get; set; }
}