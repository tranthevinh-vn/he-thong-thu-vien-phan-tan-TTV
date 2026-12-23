using System.Net;
using Library.Contracts.Dtos;

namespace Library.Client.Web.Services;

public sealed record AuthActionResult(bool Success, UserDto? User, string? Error, HttpStatusCode StatusCode)
{
    public static AuthActionResult Fail(string error, HttpStatusCode statusCode = HttpStatusCode.ServiceUnavailable) =>
        new(false, null, error, statusCode);
}

public sealed record OperationResult(bool Success, string? Error, HttpStatusCode StatusCode)
{
    public static OperationResult Fail(string error, HttpStatusCode statusCode = HttpStatusCode.ServiceUnavailable) =>
        new(false, error, statusCode);
}

public sealed record ApiResult<T>(bool Success, T? Data, string? Error)
{
    public static ApiResult<T> Fail(string error) => new(false, default, error);
}
