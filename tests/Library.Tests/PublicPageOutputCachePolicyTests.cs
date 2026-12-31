using System.Reflection;
using System.Security.Claims;
using Library.Client.Web.Controllers;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.OutputCaching;

namespace Library.Tests;

public class PublicPageOutputCachePolicyTests
{
    [Fact]
    public void CanCache_AllowsAnonymousGetAndHead()
    {
        Assert.True(PublicPageOutputCachePolicy.CanCache(CreateContext("GET")));
        Assert.True(PublicPageOutputCachePolicy.CanCache(CreateContext("HEAD")));
    }

    [Fact]
    public void CanCache_RejectsNonReadMethods()
    {
        Assert.False(PublicPageOutputCachePolicy.CanCache(CreateContext("POST")));
        Assert.False(PublicPageOutputCachePolicy.CanCache(CreateContext("PUT")));
        Assert.False(PublicPageOutputCachePolicy.CanCache(CreateContext("DELETE")));
    }

    [Fact]
    public void CanCache_RejectsAuthenticatedRequests()
    {
        var context = CreateContext("GET");
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "an@example.com")],
            "Test"));

        Assert.False(PublicPageOutputCachePolicy.CanCache(context));
    }

    [Fact]
    public void CanCache_RejectsRequestsWithTempDataCookie()
    {
        var context = CreateContext("GET");
        context.Request.Headers.Cookie = ".AspNetCore.Mvc.CookieTempDataProvider=abc; theme=light";

        Assert.False(PublicPageOutputCachePolicy.CanCache(context));
    }

    [Fact]
    public void CanCache_AllowsAnonymousRequestsWithOtherCookies()
    {
        var context = CreateContext("GET");
        context.Request.Headers.Cookie = "theme=light; consent=1";

        Assert.True(PublicPageOutputCachePolicy.CanCache(context));
    }

    [Fact]
    public void PublicReadActions_UsePublicPageOutputCachePolicy()
    {
        AssertPolicy(typeof(HomeController), nameof(HomeController.Index));
        AssertPolicy(typeof(HomeController), nameof(HomeController.Privacy));
        AssertPolicy(typeof(BooksController), nameof(BooksController.Index));
        AssertPolicy(typeof(BooksController), nameof(BooksController.Details));
    }

    [Fact]
    public void Constructor_RejectsNonPositiveDuration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PublicPageOutputCachePolicy(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PublicPageOutputCachePolicy(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public async Task CacheRequest_OnStarting_SetsMissStatus()
    {
        var (cacheContext, policy, feature) = CreateCacheContext("GET");

        await policy.CacheRequestAsync(cacheContext, CancellationToken.None);
        await feature.FireOnStartingAsync();

        Assert.Equal("MISS", cacheContext.HttpContext.Response.Headers[PublicPageOutputCachePolicy.CacheStatusHeader]);
    }

    [Fact]
    public async Task ServeFromCache_OnStarting_SetsHitStatus()
    {
        var (cacheContext, policy, feature) = CreateCacheContext("GET");

        await policy.CacheRequestAsync(cacheContext, CancellationToken.None);
        await policy.ServeFromCacheAsync(cacheContext, CancellationToken.None);
        await feature.FireOnStartingAsync();

        Assert.Equal("HIT", cacheContext.HttpContext.Response.Headers[PublicPageOutputCachePolicy.CacheStatusHeader]);
    }

    [Fact]
    public async Task ServeResponse_AllowsTempDataDeletionCookie()
    {
        var (cacheContext, policy, _) = CreateCacheContext("GET");
        cacheContext.AllowCacheStorage = true;
        cacheContext.HttpContext.Response.Headers["Set-Cookie"] =
            ".AspNetCore.Mvc.CookieTempDataProvider=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/; samesite=lax; httponly";

        await policy.ServeResponseAsync(cacheContext, CancellationToken.None);

        Assert.True(cacheContext.AllowCacheStorage);
        Assert.False(cacheContext.HttpContext.Response.Headers.ContainsKey(PublicPageOutputCachePolicy.CacheStatusHeader));
    }

    [Fact]
    public async Task ServeResponse_RejectsOtherCookies()
    {
        var (cacheContext, policy, _) = CreateCacheContext("GET");
        cacheContext.AllowCacheStorage = true;
        cacheContext.HttpContext.Response.Headers["Set-Cookie"] =
            ".AspNetCore.Antiforgery.abc=token; path=/; httponly";

        await policy.ServeResponseAsync(cacheContext, CancellationToken.None);

        Assert.False(cacheContext.AllowCacheStorage);
    }

    private static DefaultHttpContext CreateContext(string method)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        return context;
    }

    private static (OutputCacheContext Context, PublicPageOutputCachePolicy Policy, TriggerResponseFeature Feature) CreateCacheContext(string method)
    {
        var httpContext = CreateContext(method);
        var feature = new TriggerResponseFeature();
        httpContext.Features.Set<IHttpResponseFeature>(feature);
        var policy = new PublicPageOutputCachePolicy(TimeSpan.FromSeconds(30));
        return (new OutputCacheContext { HttpContext = httpContext }, policy, feature);
    }

    private static void AssertPolicy(Type controllerType, string actionName)
    {
        var method = controllerType.GetMethod(actionName);
        Assert.NotNull(method);
        var attribute = method!.GetCustomAttribute<OutputCacheAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal(PublicPageOutputCachePolicy.PolicyName, attribute!.PolicyName);
    }

    private sealed class TriggerResponseFeature : HttpResponseFeature
    {
        private readonly List<(Func<object, Task> Callback, object State)> _callbacks = new();

        public override void OnStarting(Func<object, Task> callback, object state) =>
            _callbacks.Add((callback, state));

        public async Task FireOnStartingAsync()
        {
            foreach (var (callback, state) in _callbacks)
            {
                await callback(state);
            }
        }
    }
}
