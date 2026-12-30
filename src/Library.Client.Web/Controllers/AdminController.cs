using System.Text;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

[Authorize(Roles = "Librarian")]
public class AdminController : Controller
{
    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private readonly LibraryApiClient _api;
    private readonly IWebHostEnvironment _environment;

    public AdminController(LibraryApiClient api, IWebHostEnvironment environment)
    {
        _api = api;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? status, CancellationToken ct = default)
    {
        var model = new AdminDashboardViewModel { Status = status };

        try
        {
            var statisticsTask = _api.GetReservationStatisticsAsync(ct);
            var reservationsTask = _api.GetAllReservationsAsync(status, 100, ct);
            var booksTask = _api.GetBooksAsync(null, 1, 1, ct: ct);
            var usersTask = _api.GetUsersAsync(ct);
            var shelvesTask = _api.GetShelvesAsync(ct);
            var branchesTask = _api.GetBranchesAsync(includeInactive: true, ct: ct);

            await Task.WhenAll(statisticsTask, reservationsTask, booksTask, usersTask, shelvesTask, branchesTask);

            model.Statistics = statisticsTask.Result ?? new();
            model.Reservations = reservationsTask.Result ?? new();
            model.TotalBooks = booksTask.Result?.Total ?? 0;
            model.TotalUsers = usersTask.Result?.Count ?? 0;
            model.TotalShelves = shelvesTask.Result?.Count ?? 0;
            model.TotalBranches = branchesTask.Result?.Count ?? 0;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được dữ liệu quản trị. Vui lòng kiểm tra API và thử lại.";
        }

        return View(model);
    }

    public async Task<IActionResult> Books(string? q, bool includeArchived = false, CancellationToken ct = default)
    {
        var model = new AdminBooksViewModel { Query = q, IncludeArchived = includeArchived };
        try
        {
            var booksTask = _api.GetBooksAsync(q, 1, 100, includeArchived: includeArchived, ct: ct);
            var shelvesTask = _api.GetShelvesAsync(ct);
            var branchesTask = _api.GetBranchesAsync(includeInactive: true, ct: ct);
            await Task.WhenAll(booksTask, shelvesTask, branchesTask);
            model.Books = booksTask.Result ?? new PagedResult<BookDto>();
            model.Shelves = shelvesTask.Result ?? new List<ShelfDto>();
            model.Branches = branchesTask.Result ?? new List<BranchDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được danh mục sách.";
        }

        return View(model);
    }

    public async Task<IActionResult> Inventory(bool includeArchivedCopies = false, Guid? bookId = null, CancellationToken ct = default)
    {
        var model = new AdminInventoryViewModel { ShowArchivedCopies = includeArchivedCopies };
        try
        {
            var copiesTask = _api.GetCopiesAsync(includeArchivedCopies, bookId, ct);
            var booksTask = _api.GetBooksAsync(null, 1, 200, includeArchived: true, ct: ct);
            var branchesTask = _api.GetBranchesAsync(includeInactive: true, ct: ct);
            var shelvesTask = _api.GetShelvesAsync(ct);
            await Task.WhenAll(copiesTask, booksTask, branchesTask, shelvesTask);
            model.Copies = copiesTask.Result.Data ?? new List<AdminBookCopyDto>();
            model.Books = booksTask.Result ?? new PagedResult<BookDto>();
            model.Branches = branchesTask.Result ?? new List<BranchDto>();
            model.Shelves = shelvesTask.Result ?? new List<ShelfDto>();
            if (!copiesTask.Result.Success) model.Error = copiesTask.Result.Error;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được dữ liệu kho sách.";
        }

        return View(model);
    }

    public async Task<IActionResult> Transfers(CancellationToken ct = default)
    {
        var model = new AdminTransfersViewModel();
        try
        {
            var transfersTask = _api.GetTransfersAsync(ct: ct);
            var copiesTask = _api.GetCopiesAsync(false, null, ct);
            var branchesTask = _api.GetBranchesAsync(includeInactive: true, ct: ct);
            await Task.WhenAll(transfersTask, copiesTask, branchesTask);
            model.Transfers = transfersTask.Result.Data ?? new List<TransferDto>();
            model.AvailableCopies = (copiesTask.Result.Data ?? new List<AdminBookCopyDto>())
                .Where(c => c.Status == Library.Contracts.Enums.BookCopyStatus.Available && c.BranchId is not null)
                .ToList();
            model.Branches = branchesTask.Result ?? new List<BranchDto>();
            if (!transfersTask.Result.Success) model.Error = transfersTask.Result.Error;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được dữ liệu luân chuyển.";
        }

        return View(model);
    }

    public async Task<IActionResult> Branches(CancellationToken ct = default)
    {
        var model = new AdminBranchesViewModel();
        try
        {
            model.Branches = await _api.GetBranchesAsync(includeInactive: true, ct: ct) ?? new List<BranchDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được danh sách chi nhánh.";
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBook([FromForm] BookUpsertRequest request, Guid? id, IFormFile? coverFile, CancellationToken ct = default)
    {
        if (coverFile is not null && coverFile.Length > 0)
        {
            var saved = await SaveCoverAsync(coverFile, ct);
            if (saved.Error is not null)
            {
                TempData["Error"] = saved.Error;
                return RedirectToAction(nameof(Books));
            }
            request.CoverImageUrl = saved.Url;
        }

        var result = id is null
            ? await _api.CreateBookAsync(request, ct)
            : await _api.UpdateBookAsync(id.Value, request, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? (id is null ? "Đã thêm sách mới." : "Đã cập nhật sách.")
            : result.Error ?? "Không lưu được sách.";
        return RedirectToAction(nameof(Books), new { includeArchived = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ArchiveBook(Guid id, CancellationToken ct = default)
    {
        var result = await _api.ArchiveBookAsync(id, true, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã lưu trữ sách." : result.Error ?? "Không lưu trữ được sách.";
        return RedirectToAction(nameof(Books), new { includeArchived = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestoreBook(Guid id, CancellationToken ct = default)
    {
        var result = await _api.ArchiveBookAsync(id, false, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã khôi phục sách." : result.Error ?? "Không khôi phục được sách.";
        return RedirectToAction(nameof(Books), new { includeArchived = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCopy(BookCopyUpsertRequest request, Guid? id, bool includeArchivedCopies = false, CancellationToken ct = default)
    {
        var result = id is null
            ? await _api.CreateCopyAsync(request, ct)
            : await _api.UpdateCopyAsync(id.Value, request, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? (id is null ? "Đã thêm bản sách." : "Đã cập nhật bản sách.")
            : result.Error ?? "Không lưu được bản sách.";
        return RedirectToAction(nameof(Inventory), new { includeArchivedCopies });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ArchiveCopy(Guid id, bool includeArchivedCopies = false, CancellationToken ct = default)
    {
        var result = await _api.ArchiveCopyAsync(id, true, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã lưu trữ bản sách." : result.Error ?? "Không lưu trữ được bản sách.";
        return RedirectToAction(nameof(Inventory), new { includeArchivedCopies });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestoreCopy(Guid id, bool includeArchivedCopies = false, CancellationToken ct = default)
    {
        var result = await _api.ArchiveCopyAsync(id, false, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã khôi phục bản sách." : result.Error ?? "Không khôi phục được bản sách.";
        return RedirectToAction(nameof(Inventory), new { includeArchivedCopies });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveShelf(ShelfUpsertRequest request, Guid? id, CancellationToken ct = default)
    {
        var result = id is null
            ? await _api.CreateShelfAsync(request, ct)
            : await _api.UpdateShelfAsync(id.Value, request, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? (id is null ? "Đã thêm kệ sách." : "Đã cập nhật kệ sách.")
            : result.Error ?? "Không lưu được kệ sách.";
        return RedirectToAction(nameof(Inventory));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteShelf(Guid id, CancellationToken ct = default)
    {
        var result = await _api.DeleteShelfAsync(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã xóa kệ sách." : result.Error ?? "Không xóa được kệ sách.";
        return RedirectToAction(nameof(Inventory));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBranch(BranchUpsertRequest request, Guid? id, CancellationToken ct = default)
    {
        var result = id is null
            ? await _api.CreateBranchAsync(request, ct)
            : await _api.UpdateBranchAsync(id.Value, request, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? (id is null ? "Đã thêm chi nhánh." : "Đã cập nhật chi nhánh.")
            : result.Error ?? "Không lưu được chi nhánh.";
        return RedirectToAction(nameof(Branches));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTransfer(CreateTransferRequest request, CancellationToken ct = default)
    {
        var result = await _api.CreateTransferAsync(request, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã tạo yêu cầu luân chuyển." : result.Error ?? "Không tạo được yêu cầu luân chuyển.";
        return RedirectToAction(nameof(Transfers));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveTransfer(Guid id, CancellationToken ct = default)
        => await TransferActionAsync(id, _api.ApproveTransferAsync, "Đã duyệt yêu cầu luân chuyển.", "Không duyệt được yêu cầu.", ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectTransfer(Guid id, CancellationToken ct = default)
        => await TransferActionAsync(id, _api.RejectTransferAsync, "Đã từ chối yêu cầu và trả bản sách về trạng thái sẵn sàng.", "Không từ chối được yêu cầu.", ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteTransfer(Guid id, CancellationToken ct = default)
        => await TransferActionAsync(id, _api.CompleteTransferAsync, "Đã hoàn tất luân chuyển và cập nhật chi nhánh bản sách.", "Không hoàn tất được yêu cầu.", ct);

    private async Task<IActionResult> TransferActionAsync(Guid id, Func<Guid, CancellationToken, Task<ApiResult<TransferDto>>> action, string success, string fallbackError, CancellationToken ct)
    {
        var result = await action(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? success : result.Error ?? fallbackError;
        return RedirectToAction(nameof(Transfers));
    }

    public async Task<IActionResult> ExportCsv(CancellationToken ct = default)
    {
        var result = await _api.ExportBooksCsvAsync(ct);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không xuất được CSV.";
            return RedirectToAction(nameof(Books));
        }

        return File(Encoding.UTF8.GetBytes(result.Data), "text/csv; charset=utf-8", "books.csv");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportCsv(IFormFile? csvFile, CancellationToken ct = default)
    {
        if (csvFile is null || csvFile.Length == 0)
        {
            TempData["Error"] = "Vui lòng chọn tệp CSV.";
            return RedirectToAction(nameof(Books));
        }

        using var reader = new StreamReader(csvFile.OpenReadStream(), Encoding.UTF8);
        var csv = await reader.ReadToEndAsync(ct);
        var result = await _api.ImportBooksCsvAsync(csv, ct);
        if (!result.Success || result.Data is null)
        {
            TempData["Error"] = result.Error ?? "Không nhập được CSV.";
            return RedirectToAction(nameof(Books));
        }

        var data = result.Data;
        var message = $"Nhập CSV: thêm {data.Imported}, cập nhật {data.Updated}, bỏ qua {data.Skipped}.";
        if (data.Errors.Count > 0)
        {
            TempData["Error"] = message + " Lỗi: " + string.Join("; ", data.Errors.Take(5));
        }
        else
        {
            TempData["Message"] = message;
        }

        return RedirectToAction(nameof(Books));
    }

    private async Task<(string? Url, string? Error)> SaveCoverAsync(IFormFile file, CancellationToken ct)
    {
        const long maxBytes = 5 * 1024 * 1024;
        if (file.Length > maxBytes)
        {
            return (null, "Ảnh bìa không được vượt quá 5MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (!AllowedImageExtensions.Contains(extension))
        {
            return (null, "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP.");
        }

        if (!HasValidImageSignature(await ReadHeaderAsync(file, ct), extension))
        {
            return (null, "Nội dung tệp không phải ảnh JPG, PNG hoặc WEBP hợp lệ.");
        }

        var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;
        var directory = Path.Combine(webRoot, "uploads", "covers");
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var path = Path.Combine(directory, fileName);
        await using (var stream = System.IO.File.Create(path))
        {
            await file.CopyToAsync(stream, ct);
        }

        return ($"/uploads/covers/{fileName}", null);
    }

    private static async Task<byte[]> ReadHeaderAsync(IFormFile file, CancellationToken ct)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);
        return read == header.Length ? header : header[..read];
    }

    private static bool HasValidImageSignature(byte[] header, string extension)
    {
        var ext = extension.ToLowerInvariant();
        if (ext is ".jpg" or ".jpeg")
        {
            return header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (ext == ".png")
        {
            ReadOnlySpan<byte> signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
            return header.Length >= signature.Length && header.AsSpan(0, signature.Length).SequenceEqual(signature);
        }

        if (ext == ".webp")
        {
            return header.Length >= 12
                && header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
                && header.AsSpan(8, 4).SequenceEqual("WEBP"u8);
        }

        return false;
    }
}
