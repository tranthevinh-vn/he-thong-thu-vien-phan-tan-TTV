using Library.Api.Security;
using Library.Contracts.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Library.Tests;

public class ApiKeyEndpointFilterTests
{
    [Fact]
    public async Task MissingKey_ReturnsUnauthorized()
    {
        var context = CreateContext("secret");
        var result = await InvokeAsync(context, () => { });

        Assert.Equal(StatusCodes.Status401Unauthorized, await ExecuteAsync(result, context));
    }

    [Fact]
    public async Task WrongKey_ReturnsUnauthorized()
    {
        var context = CreateContext("secret");
        context.HttpContext.Request.Headers["X-Api-Key"] = "other";

        var result = await InvokeAsync(context, () => { });

        Assert.Equal(StatusCodes.Status401Unauthorized, await ExecuteAsync(result, context));
    }

    [Fact]
    public async Task CorrectKey_InvokesNext()
    {
        var context = CreateContext("secret");
        context.HttpContext.Request.Headers["X-Api-Key"] = "secret";

        var called = false;
        var result = await InvokeAsync(context, () => called = true);

        Assert.True(called);
        Assert.NotNull(result);
        Assert.NotEqual(StatusCodes.Status401Unauthorized, context.HttpContext.Response.StatusCode);
    }

    [Fact]
    public async Task EmptyConfiguredKey_ReturnsUnauthorized()
    {
        var context = CreateContext("");
        var called = false;

        var result = await InvokeAsync(context, () => called = true);

        Assert.False(called);
        Assert.Equal(StatusCodes.Status401Unauthorized, await ExecuteAsync(result, context));
    }

    [Fact]
    public async Task CustomHeaderName_IsRespected()
    {
        var context = CreateContext("secret", "X-Custom-Key");
        context.HttpContext.Request.Headers["X-Custom-Key"] = "secret";
        var called = false;

        await InvokeAsync(context, () => called = true);
        Assert.True(called);
    }

    private static EndpointFilterInvocationContext CreateContext(string key, string headerName = "X-Api-Key")
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IOptions<ApiKeyOptions>>(Options.Create(new ApiKeyOptions
        {
            HeaderName = headerName,
            Value = key
        }));

        var httpContext = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };

        return new TestFilterContext(httpContext);
    }

    private static async Task<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        Action nextAction)
    {
        var filter = new ApiKeyEndpointFilter();
        return await filter.InvokeAsync(context, _ =>
        {
            nextAction();
            return ValueTask.FromResult<object?>(Results.Ok());
        });
    }

    private static async Task<int> ExecuteAsync(object? result, EndpointFilterInvocationContext context)
    {
        var httpResult = Assert.IsAssignableFrom<IResult>(result);
        await httpResult.ExecuteAsync(context.HttpContext);
        return context.HttpContext.Response.StatusCode;
    }

    private sealed class TestFilterContext : EndpointFilterInvocationContext
    {
        public TestFilterContext(HttpContext httpContext) => HttpContext = httpContext;

        public override HttpContext HttpContext { get; }
        public override IList<object?> Arguments { get; } = new List<object?>();

        public override T GetArgument<T>(int index) => (T)Arguments[index]!;
    }
}
