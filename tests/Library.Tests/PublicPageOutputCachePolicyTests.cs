using System.Reflection;
using System.Security.Claims;
using Library.Client.Web.Controllers;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Http;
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

    private static DefaultHttpContext CreateContext(string method)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        return context;
    }

    private static void AssertPolicy(Type controllerType, string actionName)
    {
        var method = controllerType.GetMethod(actionName);
        Assert.NotNull(method);
        var attribute = method!.GetCustomAttribute<OutputCacheAttribute>();
        Assert.NotNull(attribute);
        Assert.Equal(PublicPageOutputCachePolicy.PolicyName, attribute!.PolicyName);
    }
}
