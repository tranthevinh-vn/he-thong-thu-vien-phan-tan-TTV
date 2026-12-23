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
    public int TotalBranches { get; set; }
}

public class AdminBooksViewModel
{
    public PagedResult<BookDto> Books { get; set; } = new();
    public List<ShelfDto> Shelves { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = new();
    public bool IncludeArchived { get; set; }
    public string? Query { get; set; }
    public string? Error { get; set; }
}

public class AdminBranchesViewModel
{
    public List<BranchDto> Branches { get; set; } = new();
    public string? Error { get; set; }
}

public class AdminInventoryViewModel
{
    public List<AdminBookCopyDto> Copies { get; set; } = new();
    public PagedResult<BookDto> Books { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = new();
    public List<ShelfDto> Shelves { get; set; } = new();
    public string? Error { get; set; }
    public bool ShowArchivedCopies { get; set; }
}

public class AdminTransfersViewModel
{
    public List<TransferDto> Transfers { get; set; } = new();
    public List<AdminBookCopyDto> AvailableCopies { get; set; } = new();
    public List<BranchDto> Branches { get; set; } = new();
    public string? Error { get; set; }
}
