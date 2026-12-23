using Library.Api.Services;
using Library.Client.Web.Services;
using Library.Contracts.Options;
using Library.Contracts.Security;
using Library.Data;
using Library.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Library.Tests;

public class AuthDomainTests
{
    [Fact]
    public void SeedUsers_AllUseDemoPasswordHash()
    {
        var hasher = new PasswordHasher<User>();

        Assert.All(SeedData.Users, user =>
        {
            Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
            Assert.NotEqual(SeedData.DemoPassword, user.PasswordHash);
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash!, SeedData.DemoPassword);
            Assert.Equal(PasswordVerificationResult.Success, result);
        });
    }

    [Fact]
    public void PasswordService_HashesAndVerifiesPassword()
    {
        var service = new UserPasswordService();
        var user = new User { Id = Guid.NewGuid(), Name = "Test", Email = "test@example.com" };

        var hash = service.Hash(user, "Secret@123");
        user.PasswordHash = hash;

        Assert.NotEqual("Secret@123", hash);
        Assert.True(service.Verify(user, "Secret@123"));
        Assert.False(service.Verify(user, "Other@123"));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("abc1", false)]
    [InlineData("abcdefgh", false)]
    [InlineData("12345678", false)]
    [InlineData("Password1", true)]
    [InlineData("ThuVien@123", true)]
    public void PasswordPolicy_ValidatesMinimumRules(string? password, bool expected)
    {
        Assert.Equal(expected, PasswordPolicy.Validate(password) is null);
    }

    [Fact]
    public async Task ApiRateLimiter_FailsOpen_WhenRedisDisabled()
    {
        var provider = new RedisConnectionProvider(
            Options.Create(new RedisOptions { Enabled = false }),
            NullLogger<RedisConnectionProvider>.Instance);
        var limiter = new RedisRateLimiter(
            provider,
            Options.Create(new RedisOptions { Enabled = false }),
            Options.Create(new RateLimitOptions { Enabled = true }),
            NullLogger<RedisRateLimiter>.Instance);

        Assert.True(await limiter.IsAllowedAsync("login", "a@example.com", 1, TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public async Task ClientRateLimiter_FailsOpen_WhenRedisDisabled()
    {
        var limiter = new ClientRateLimiter(
            Options.Create(new RedisOptions { Enabled = false }),
            Options.Create(new RateLimitOptions { Enabled = true }),
            NullLogger<ClientRateLimiter>.Instance);

        Assert.True(await limiter.IsAllowedAsync("login", "a@example.com", 1, TimeSpan.FromMinutes(1)));
    }
}
