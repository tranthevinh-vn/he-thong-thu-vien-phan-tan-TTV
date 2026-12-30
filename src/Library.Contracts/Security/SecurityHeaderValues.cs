namespace Library.Contracts.Security;

public static class SecurityHeaderValues
{
    public const string ContentSecurityPolicy =
        "frame-ancestors 'none'; base-uri 'self'; object-src 'none'; form-action 'self'";

    public static IReadOnlyDictionary<string, string> All { get; } = new Dictionary<string, string>
    {
        ["X-Content-Type-Options"] = "nosniff",
        ["X-Frame-Options"] = "DENY",
        ["Referrer-Policy"] = "strict-origin-when-cross-origin",
        ["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()",
        ["Content-Security-Policy"] = ContentSecurityPolicy
    };
}
