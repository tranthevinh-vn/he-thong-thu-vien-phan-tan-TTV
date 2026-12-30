using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Contracts.Dtos;

namespace Library.Client.Web.Services;

public class LibraryApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;

    public LibraryApiClient(HttpClient http) => _http = http;

    public async Task<PagedResult<BookDto>?> GetBooksAsync(
        string? q,
        int page,
        int pageSize,
        string? category = null,
        Guid? shelfId = null,
        bool availableOnly = false,
        string? author = null,
        string? publisher = null,
        int? yearFrom = null,
        int? yearTo = null,
        Guid? branchId = null,
        string? sort = null,
        bool includeArchived = false,
        bool featuredOnly = false,
        CancellationToken ct = default)
    {
        var url = $"/books?page={page}&pageSize={pageSize}&availableOnly={(availableOnly ? "true" : "false")}&includeArchived={(includeArchived ? "true" : "false")}";
        if (!string.IsNullOrWhiteSpace(q)) url += $"&q={Uri.EscapeDataString(q)}";
        if (!string.IsNullOrWhiteSpace(category)) url += $"&category={Uri.EscapeDataString(category)}";
        if (shelfId is not null) url += $"&shelfId={shelfId}";
        if (!string.IsNullOrWhiteSpace(author)) url += $"&author={Uri.EscapeDataString(author)}";
        if (!string.IsNullOrWhiteSpace(publisher)) url += $"&publisher={Uri.EscapeDataString(publisher)}";
        if (yearFrom is not null) url += $"&yearFrom={yearFrom}";
        if (yearTo is not null) url += $"&yearTo={yearTo}";
        if (branchId is not null) url += $"&branchId={branchId}";
        if (!string.IsNullOrWhiteSpace(sort)) url += $"&sort={Uri.EscapeDataString(sort)}";
        if (featuredOnly) url += "&featuredOnly=true";

        return await _http.GetFromJsonAsync<PagedResult<BookDto>>(url, JsonOptions, ct);
    }

    public async Task<List<string>?> GetCategoriesAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<string>>("/books/categories", JsonOptions, ct);

    public async Task<PublicStatisticsDto?> GetPublicStatisticsAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<PublicStatisticsDto>("/statistics/public", JsonOptions, ct);

    public async Task<List<ShelfDto>?> GetShelvesAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<ShelfDto>>("/shelves", JsonOptions, ct);

    public async Task<List<BranchDto>?> GetBranchesAsync(bool includeInactive = false, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<BranchDto>>($"/branches?includeInactive={includeInactive}", JsonOptions, ct);

    public async Task<List<BookDto>?> GetBookRecommendationsAsync(Guid id, int take = 4, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<BookDto>>($"/books/{id}/recommendations?take={take}", JsonOptions, ct);

    public async Task<BookDetailDto?> GetBookAsync(Guid id, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/books/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookDetailDto>(JsonOptions, ct);
    }

    public async Task<List<UserDto>?> GetUsersAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<UserDto>>("/users", JsonOptions, ct);

    public async Task<UserDto?> GetUserAsync(Guid userId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/users/{userId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(JsonOptions, ct);
    }

    public Task<AuthActionResult> LoginAsync(string email, string password, CancellationToken ct = default)
        => PostUserAsync("/auth/login", new LoginRequest { Email = email, Password = password }, "Đăng nhập không thành công.", ct);

    public Task<AuthActionResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        => PostUserAsync("/auth/register", request, "Không tạo được tài khoản.", ct);

    public async Task<AuthActionResult> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.PutAsJsonAsync($"/users/{userId}/profile", request, JsonOptions, ct);
            if (!response.IsSuccessStatusCode)
                return AuthActionResult.Fail(await ReadErrorAsync(response, ct) ?? "Không cập nhật được hồ sơ.", response.StatusCode);
            var user = await response.Content.ReadFromJsonAsync<UserDto>(JsonOptions, ct);
            return user is null ? AuthActionResult.Fail("Library API trả về dữ liệu không hợp lệ.") : new AuthActionResult(true, user, null, response.StatusCode);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return AuthActionResult.Fail("Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    public async Task<OperationResult> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/auth/change-password", request, JsonOptions, ct);
            if (!response.IsSuccessStatusCode)
                return OperationResult.Fail(await ReadErrorAsync(response, ct) ?? "Không đổi được mật khẩu.", response.StatusCode);
            return new OperationResult(true, null, response.StatusCode);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return OperationResult.Fail("Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    private async Task<AuthActionResult> PostUserAsync<TRequest>(string url, TRequest request, string fallbackError, CancellationToken ct)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(url, request, JsonOptions, ct);
            if (!response.IsSuccessStatusCode)
                return AuthActionResult.Fail(await ReadErrorAsync(response, ct) ?? fallbackError, response.StatusCode);
            var user = await response.Content.ReadFromJsonAsync<UserDto>(JsonOptions, ct);
            return user is null ? AuthActionResult.Fail("Library API trả về dữ liệu không hợp lệ.") : new AuthActionResult(true, user, null, response.StatusCode);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return AuthActionResult.Fail("Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    public async Task<ReservationActionResult> CreateReservationAsync(Guid userId, Guid bookId, Guid? branchId = null, CancellationToken ct = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("/reservations",
                new CreateReservationRequest { UserId = userId, BookId = bookId, BranchId = branchId }, JsonOptions, ct);
            if (!response.IsSuccessStatusCode)
                return new ReservationActionResult(null, await ReadErrorAsync(response, ct) ?? "Không tạo được đơn đặt mượn.");
            var reservation = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions, ct);
            return reservation is null ? new ReservationActionResult(null, "Library API trả về dữ liệu không hợp lệ.") : new ReservationActionResult(reservation, null);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new ReservationActionResult(null, "Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    public async Task<ReservationDto?> GetReservationAsync(Guid id, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"/reservations/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions, ct);
    }

    public async Task<List<ReservationDto>?> GetUserReservationsAsync(Guid userId, string? status = null, CancellationToken ct = default)
    {
        var url = $"/users/{userId}/reservations";
        if (!string.IsNullOrWhiteSpace(status)) url += $"?status={Uri.EscapeDataString(status)}";
        return await _http.GetFromJsonAsync<List<ReservationDto>>(url, JsonOptions, ct);
    }

    public async Task<List<ReservationDto>?> GetAllReservationsAsync(string? status = null, int take = 100, CancellationToken ct = default)
    {
        var url = $"/reservations?take={Math.Clamp(take, 1, 200)}";
        if (!string.IsNullOrWhiteSpace(status)) url += $"&status={Uri.EscapeDataString(status)}";
        return await _http.GetFromJsonAsync<List<ReservationDto>>(url, JsonOptions, ct);
    }

    public async Task<List<ReservationDto>?> GetRecentReservationsAsync(int take = 20, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<ReservationDto>>($"/reservations/recent?take={Math.Clamp(take, 1, 50)}", JsonOptions, ct);

    public async Task<ReservationStatisticsDto?> GetReservationStatisticsAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<ReservationStatisticsDto>("/statistics/reservations", JsonOptions, ct);

    public async Task<List<AuditLogDto>?> GetReservationAuditAsync(Guid id, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<AuditLogDto>>($"/reservations/{id}/audit", JsonOptions, ct);

    public Task<ReservationActionResult> BorrowAsync(Guid id, CancellationToken ct = default)
        => PostReservationActionAsync($"/reservations/{id}/borrow", "Không thể mượn sách. Vui lòng thử lại.", ct);

    public Task<ReservationActionResult> CancelAsync(Guid id, CancellationToken ct = default)
        => PostReservationActionAsync($"/reservations/{id}/cancel", "Không thể hủy đơn. Vui lòng thử lại.", ct);

    public Task<ReservationActionResult> ReturnAsync(Guid id, CancellationToken ct = default)
        => PostReservationActionAsync($"/reservations/{id}/return", "Không thể trả sách. Vui lòng thử lại.", ct);

    public Task<ReservationActionResult> RenewAsync(Guid id, CancellationToken ct = default)
        => PostReservationActionAsync($"/reservations/{id}/renew", "Không thể gia hạn. Vui lòng thử lại.", ct);

    private async Task<ReservationActionResult> PostReservationActionAsync(string url, string fallbackError, CancellationToken ct)
    {
        try
        {
            var response = await _http.PostAsync(url, content: null, ct);
            if (!response.IsSuccessStatusCode)
                return new ReservationActionResult(null, await ReadErrorAsync(response, ct) ?? fallbackError);
            var reservation = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions, ct);
            return reservation is null ? new ReservationActionResult(null, "Library API trả về dữ liệu không hợp lệ.") : new ReservationActionResult(reservation, null);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new ReservationActionResult(null, "Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    public async Task<List<NotificationDto>?> GetNotificationsAsync(bool unreadOnly = false, int take = 100, CancellationToken ct = default)
        => await SendJsonAsync<List<NotificationDto>>(HttpMethod.Get, $"/notifications?unreadOnly={unreadOnly}&take={take}", ct: ct) is { Success: true } r ? r.Data : null;

    public async Task<ApiResult<List<NotificationDto>>> GetRecentNotificationsAsync(int take = 50, CancellationToken ct = default)
        => await SendJsonAsync<List<NotificationDto>>(HttpMethod.Get, $"/notifications/recent?take={take}", ct: ct);

    public async Task<ApiResult<int>> GetUnreadNotificationCountAsync(CancellationToken ct = default)
        => await SendJsonAsync<int>(HttpMethod.Get, "/notifications/unread-count", ct: ct);

    public Task<ApiResult<NotificationDto>> MarkNotificationReadAsync(Guid id, CancellationToken ct = default)
        => SendJsonAsync<NotificationDto>(HttpMethod.Post, $"/notifications/{id}/read", null, ct);

    public Task<ApiResult<object>> MarkAllNotificationsReadAsync(CancellationToken ct = default)
        => SendJsonAsync<object>(HttpMethod.Post, "/notifications/read-all", null, ct);

    public Task<ApiResult<List<TransferDto>>> GetTransfersAsync(string? status = null, CancellationToken ct = default)
        => SendJsonAsync<List<TransferDto>>(HttpMethod.Get, string.IsNullOrWhiteSpace(status) ? "/transfers" : $"/transfers?status={Uri.EscapeDataString(status)}", null, ct);

    public Task<ApiResult<TransferDto>> CreateTransferAsync(CreateTransferRequest request, CancellationToken ct = default)
        => SendJsonAsync<TransferDto>(HttpMethod.Post, "/transfers", request, ct);

    public Task<ApiResult<TransferDto>> ApproveTransferAsync(Guid id, CancellationToken ct = default)
        => SendJsonAsync<TransferDto>(HttpMethod.Post, $"/transfers/{id}/approve", null, ct);

    public Task<ApiResult<TransferDto>> RejectTransferAsync(Guid id, CancellationToken ct = default)
        => SendJsonAsync<TransferDto>(HttpMethod.Post, $"/transfers/{id}/reject", null, ct);

    public Task<ApiResult<TransferDto>> CompleteTransferAsync(Guid id, CancellationToken ct = default)
        => SendJsonAsync<TransferDto>(HttpMethod.Post, $"/transfers/{id}/complete", null, ct);

    public Task<ApiResult<Guid>> CreateBookAsync(BookUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Post, "/admin/books", request, ct);

    public Task<ApiResult<Guid>> UpdateBookAsync(Guid id, BookUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Put, $"/admin/books/{id}", request, ct);

    public Task<ApiResult<object>> ArchiveBookAsync(Guid id, bool archive, CancellationToken ct = default)
        => SendJsonAsync<object>(HttpMethod.Post, $"/admin/books/{id}/{(archive ? "archive" : "restore")}", null, ct);

    public Task<ApiResult<List<AdminBookCopyDto>>> GetCopiesAsync(bool includeArchived = false, Guid? bookId = null, CancellationToken ct = default)
        => SendJsonAsync<List<AdminBookCopyDto>>(HttpMethod.Get, $"/admin/copies?includeArchived={includeArchived}{(bookId is null ? "" : $"&bookId={bookId}")}", null, ct);

    public Task<ApiResult<Guid>> CreateCopyAsync(BookCopyUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Post, "/admin/copies", request, ct);

    public Task<ApiResult<Guid>> UpdateCopyAsync(Guid id, BookCopyUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Put, $"/admin/copies/{id}", request, ct);

    public Task<ApiResult<object>> ArchiveCopyAsync(Guid id, bool archive, CancellationToken ct = default)
        => SendJsonAsync<object>(HttpMethod.Post, $"/admin/copies/{id}/{(archive ? "archive" : "restore")}", null, ct);

    public Task<ApiResult<Guid>> CreateShelfAsync(ShelfUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Post, "/admin/shelves", request, ct);

    public Task<ApiResult<Guid>> UpdateShelfAsync(Guid id, ShelfUpsertRequest request, CancellationToken ct = default)
        => SendIdAsync(HttpMethod.Put, $"/admin/shelves/{id}", request, ct);

    public Task<ApiResult<object>> DeleteShelfAsync(Guid id, CancellationToken ct = default)
        => SendJsonAsync<object>(HttpMethod.Delete, $"/admin/shelves/{id}", null, ct);

    public Task<ApiResult<BranchDto>> CreateBranchAsync(BranchUpsertRequest request, CancellationToken ct = default)
        => SendJsonAsync<BranchDto>(HttpMethod.Post, "/branches", request, ct);

    public Task<ApiResult<BranchDto>> UpdateBranchAsync(Guid id, BranchUpsertRequest request, CancellationToken ct = default)
        => SendJsonAsync<BranchDto>(HttpMethod.Put, $"/branches/{id}", request, ct);

    public async Task<ApiResult<string>> ExportBooksCsvAsync(CancellationToken ct = default)
    {
        try
        {
            var response = await _http.GetAsync("/admin/books/export", ct);
            if (!response.IsSuccessStatusCode)
                return ApiResult<string>.Fail(await ReadErrorAsync(response, ct) ?? "Không xuất được CSV.");
            return new ApiResult<string>(true, await response.Content.ReadAsStringAsync(ct), null);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return ApiResult<string>.Fail("Không kết nối được Library API.");
        }
    }

    public async Task<ApiResult<ImportResultDto>> ImportBooksCsvAsync(string csv, CancellationToken ct = default)
    {
        try
        {
            using var content = new StringContent(csv, Encoding.UTF8, "text/csv");
            var response = await _http.PostAsync("/admin/books/import", content, ct);
            if (!response.IsSuccessStatusCode)
                return ApiResult<ImportResultDto>.Fail(await ReadErrorAsync(response, ct) ?? "Không nhập được CSV.");
            var data = await response.Content.ReadFromJsonAsync<ImportResultDto>(JsonOptions, ct);
            return data is null ? ApiResult<ImportResultDto>.Fail("Library API trả về dữ liệu không hợp lệ.") : new ApiResult<ImportResultDto>(true, data, null);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return ApiResult<ImportResultDto>.Fail("Không kết nối được Library API.");
        }
    }

    private async Task<ApiResult<Guid>> SendIdAsync(HttpMethod method, string url, object? body, CancellationToken ct)
    {
        var result = await SendJsonAsync<IdResponse>(method, url, body, ct);
        return result.Success && result.Data is not null
            ? new ApiResult<Guid>(true, result.Data.Id, null)
            : ApiResult<Guid>.Fail(result.Error ?? "Thao tác không thành công.");
    }

    private async Task<ApiResult<T>> SendJsonAsync<T>(HttpMethod method, string url, object? body = null, CancellationToken ct = default)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body, options: JsonOptions);
            }

            var response = await _http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Fail(await ReadErrorAsync(response, ct) ?? "Thao tác không thành công.");

            if (typeof(T) == typeof(object))
            {
                return new ApiResult<T>(true, default, null);
            }

            if (typeof(T) == typeof(int))
            {
                var count = await response.Content.ReadFromJsonAsync<CountResponse>(JsonOptions, ct);
                return new ApiResult<T>(true, (T)(object)(count?.Count ?? 0), null);
            }

            var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
            return data is null ? ApiResult<T>.Fail("Library API trả về dữ liệu không hợp lệ.") : new ApiResult<T>(true, data, null);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return ApiResult<T>.Fail("Không kết nối được Library API. Vui lòng thử lại sau.");
        }
    }

    private static async Task<string?> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(content)) return null;
            using var document = JsonDocument.Parse(content);
            if (document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.String)
            {
                var message = error.GetString();
                return string.IsNullOrWhiteSpace(message) ? null : message;
            }
        }
        catch (JsonException)
        {
        }

        return null;
    }

    private sealed class IdResponse
    {
        public Guid Id { get; set; }
    }

    private sealed class CountResponse
    {
        public int Count { get; set; }
    }
}
