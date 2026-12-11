using System.Net;
using System.Security.Claims;
using Library.Client.Web.Extensions;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Library.Tests;

public class HttpHandlerTests
{
    [Fact]
    public async Task CorrelationIdHandler_AddsHeader_WhenMissing()
    {
        var inner = new TestHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var handler = new CorrelationIdHandler { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);

        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://api.local/books"), default);

        var header = Assert.Single(inner.Requests[0].Headers.GetValues(CorrelationIdHandler.HeaderName));
        Assert.True(Guid.TryParseExact(header, "N", out _));
    }

    [Fact]
    public async Task CorrelationIdHandler_KeepsExistingHeader()
    {
        var inner = new TestHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var handler = new CorrelationIdHandler { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);
        var request = new HttpRequestMessage(HttpMethod.Get, "http://api.local/books");
        request.Headers.Add(CorrelationIdHandler.HeaderName, "existing");

        await invoker.SendAsync(request, default);

        Assert.Equal("existing", inner.Requests[0].Headers.GetValues(CorrelationIdHandler.HeaderName).Single());
    }

    [Fact]
    public async Task ApiKeyHandler_AddsConfiguredKeyAndCurrentUser()
    {
        var userId = Guid.NewGuid();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LibraryApi:ApiKey"] = "secret-key"
            })
            .Build();
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) },
                    "test"))
            }
        };
        var inner = new TestHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var handler = new ApiKeyHandler(configuration, accessor) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);

        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Post, "http://api.local/reservations"), default);

        var request = inner.Requests[0];
        Assert.Equal("secret-key", request.Headers.GetValues(ApiKeyHandler.ApiKeyHeader).Single());
        Assert.Equal(userId.ToString(), request.Headers.GetValues(ApiKeyHandler.UserHeader).Single());
    }

    [Fact]
    public async Task ApiKeyHandler_OmitsUserHeader_WhenAnonymous()
    {
        var configuration = new ConfigurationBuilder().Build();
        var inner = new TestHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        var handler = new ApiKeyHandler(configuration, new HttpContextAccessor()) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);

        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "http://api.local/books"), default);

        var request = inner.Requests[0];
        Assert.False(request.Headers.Contains(ApiKeyHandler.ApiKeyHeader));
        Assert.False(request.Headers.Contains(ApiKeyHandler.UserHeader));
    }
}
