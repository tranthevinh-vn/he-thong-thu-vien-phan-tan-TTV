using Library.Contracts.Security;

namespace Library.Client.Web.Middleware;

public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            Apply(context.Response.Headers);
            return Task.CompletedTask;
        });

        await _next(context);
    }

    public static void Apply(IHeaderDictionary headers)
    {
        foreach (var (name, value) in SecurityHeaderValues.All)
        {
            headers[name] = value;
        }
    }
}
