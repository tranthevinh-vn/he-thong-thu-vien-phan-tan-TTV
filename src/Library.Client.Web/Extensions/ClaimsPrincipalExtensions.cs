using System.Security.Claims;

namespace Library.Client.Web.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : null;
    }

    public static string GetDisplayName(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Name) ?? user.Identity?.Name ?? "Bạn đọc";

    public static bool IsLibrarian(this ClaimsPrincipal user) =>
        user.IsInRole("Librarian");
}
