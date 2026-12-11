using System.Security.Claims;
using Library.Client.Web.Extensions;

namespace Library.Tests;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_ReturnsGuid_WhenClaimValid()
    {
        var id = Guid.NewGuid();
        var user = CreateUser(new Claim(ClaimTypes.NameIdentifier, id.ToString()));

        Assert.Equal(id, user.GetUserId());
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public void GetUserId_ReturnsNull_WhenClaimInvalid(string value)
    {
        var user = CreateUser(new Claim(ClaimTypes.NameIdentifier, value));

        Assert.Null(user.GetUserId());
    }

    [Fact]
    public void GetUserId_ReturnsNull_WhenClaimMissing()
    {
        Assert.Null(CreateUser().GetUserId());
    }

    [Fact]
    public void GetDisplayName_PrefersNameClaim()
    {
        var user = CreateUser(new Claim(ClaimTypes.Name, "Nguyễn Văn An"));

        Assert.Equal("Nguyễn Văn An", user.GetDisplayName());
    }

    [Fact]
    public void GetDisplayName_FallsBackToReaderLabel()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity());

        Assert.Equal("Bạn đọc", user.GetDisplayName());
    }

    [Fact]
    public void IsLibrarian_ChecksRole()
    {
        Assert.True(CreateUser(new Claim(ClaimTypes.Role, "Librarian")).IsLibrarian());
        Assert.False(CreateUser(new Claim(ClaimTypes.Role, "Reader")).IsLibrarian());
    }

    private static ClaimsPrincipal CreateUser(params Claim[] claims) =>
        new(new ClaimsIdentity(claims, authenticationType: "test"));
}
