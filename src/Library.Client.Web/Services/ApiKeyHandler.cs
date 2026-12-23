using Library.Client.Web.Extensions;

namespace Library.Client.Web.Services;

public sealed class ApiKeyHandler : DelegatingHandler
{
    public const string ApiKeyHeader = "X-Api-Key";
    public const string UserHeader = "X-User-Id";

    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiKeyHandler(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var apiKey = _configuration["LibraryApi:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            request.Headers.TryAddWithoutValidation(ApiKeyHeader, apiKey);
        }

        var httpContext = _httpContextAccessor.HttpContext;
        var userId = httpContext?.User.GetUserId();
        if (userId is not null)
        {
            request.Headers.TryAddWithoutValidation(UserHeader, userId.Value.ToString());
        }

        var clientIp = httpContext?.Connection.RemoteIpAddress?.ToString();
        if (!string.IsNullOrWhiteSpace(clientIp) && !request.Headers.Contains("X-Forwarded-For"))
        {
            request.Headers.TryAddWithoutValidation("X-Forwarded-For", clientIp);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
