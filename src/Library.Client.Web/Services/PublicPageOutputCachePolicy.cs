using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Net.Http.Headers;

namespace Library.Client.Web.Services;

public sealed class PublicPageOutputCachePolicy : IOutputCachePolicy
{
    public const string PolicyName = "PublicPage";
    public const string CacheStatusHeader = "X-OutputCache";
    private const string TempDataCookieMarker = "TempData";
    private readonly TimeSpan _duration;

    private static readonly string[] AllowedCookieNames =
    {
        ".AspNetCore.Mvc.CookieTempDataProvider"
    };

    public PublicPageOutputCachePolicy(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), "Thời gian cache phải lớn hơn 0.");
        }

        _duration = duration;
    }

    public ValueTask CacheRequestAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        var allow = CanCache(context.HttpContext);
        context.EnableOutputCaching = allow;
        context.AllowCacheLookup = allow;
        context.AllowCacheStorage = allow;
        context.AllowLocking = allow;
        if (allow)
        {
            context.ResponseExpirationTimeSpan = _duration;
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        context.HttpContext.Response.Headers[CacheStatusHeader] = "HIT";
        return ValueTask.CompletedTask;
    }

    public ValueTask ServeResponseAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        var httpContext = context.HttpContext;
        if (httpContext.Response.StatusCode != StatusCodes.Status200OK
            || !CanCache(httpContext))
        {
            context.AllowCacheStorage = false;
            return ValueTask.CompletedTask;
        }

        // Allow caching if the only Set-Cookie header(s) are the TempData deletion cookie.
        // Other cookies (e.g. antiforgery) will prevent caching.
        var setCookieValues = httpContext.Response.Headers[HeaderNames.SetCookie];
        if (setCookieValues.Count > 0)
        {
            foreach (var cookieHeader in setCookieValues)
            {
                // Extract the cookie name (everything before the first ';').
                var name = (cookieHeader ?? "").Split(';')[0].Split('=')[0].Trim();
                if (!AllowedCookieNames.Contains(name, StringComparer.OrdinalIgnoreCase))
                {
                    context.AllowCacheStorage = false;
                    return ValueTask.CompletedTask;
                }
            }
        }

        if (context.AllowCacheStorage)
        {
            httpContext.Response.Headers[CacheStatusHeader] = "MISS";
        }

        return ValueTask.CompletedTask;
    }

    public static bool CanCache(HttpContext context)
    {
        if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
        {
            return false;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            return false;
        }

        return !context.Request.Cookies.Keys.Any(key =>
            key.Contains(TempDataCookieMarker, StringComparison.OrdinalIgnoreCase));
    }
}
