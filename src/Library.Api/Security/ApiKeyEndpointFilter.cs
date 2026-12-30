using System.Security.Cryptography;
using System.Text;
using Library.Contracts.Options;
using Microsoft.Extensions.Options;

namespace Library.Api.Security;

public sealed class ApiKeyEndpointFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var options = context.HttpContext.RequestServices
            .GetRequiredService<IOptions<ApiKeyOptions>>()
            .Value;

        if (string.IsNullOrWhiteSpace(options.Value))
        {
            return Results.Json(
                new { error = "API key chưa được cấu hình." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        var provided = context.HttpContext.Request.Headers[options.HeaderName].FirstOrDefault();
        if (!Matches(provided, options.Value))
        {
            return Results.Json(
                new { error = "API key không hợp lệ hoặc bị thiếu." },
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return await next(context);
    }

    private static bool Matches(string? provided, string expected)
    {
        if (string.IsNullOrEmpty(provided))
        {
            return false;
        }

        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(provided));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        return CryptographicOperations.FixedTimeEquals(providedHash, expectedHash);
    }
}
