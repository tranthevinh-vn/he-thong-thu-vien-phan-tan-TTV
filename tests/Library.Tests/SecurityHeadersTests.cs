using Library.Client.Web.Middleware;
using Library.Contracts.Security;
using Microsoft.AspNetCore.Http;

namespace Library.Tests;

public class SecurityHeadersTests
{
    [Fact]
    public void Apply_SetsBaselineSecurityHeaders()
    {
        var headers = new HeaderDictionary();

        SecurityHeadersMiddleware.Apply(headers);

        Assert.Equal("nosniff", headers["X-Content-Type-Options"]);
        Assert.Equal("DENY", headers["X-Frame-Options"]);
        Assert.Equal("strict-origin-when-cross-origin", headers["Referrer-Policy"]);
        Assert.Equal("camera=(), microphone=(), geolocation=()", headers["Permissions-Policy"]);
        Assert.Contains("frame-ancestors 'none'", headers["Content-Security-Policy"].ToString());
        Assert.Contains("base-uri 'self'", headers["Content-Security-Policy"].ToString());
        Assert.Contains("form-action 'self'", headers["Content-Security-Policy"].ToString());
        Assert.DoesNotContain("unsafe-inline", headers["Content-Security-Policy"].ToString());
    }

    [Fact]
    public void SharedValues_AreStableForClientAndApi()
    {
        Assert.Equal(5, SecurityHeaderValues.All.Count);
        Assert.Equal("nosniff", SecurityHeaderValues.All["X-Content-Type-Options"]);
        Assert.Equal("DENY", SecurityHeaderValues.All["X-Frame-Options"]);
    }
}
