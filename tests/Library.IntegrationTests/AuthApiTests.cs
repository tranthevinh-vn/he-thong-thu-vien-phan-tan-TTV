using System.Net;
using System.Net.Http.Json;
using Library.Contracts.Dtos;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.IntegrationTests;

[Collection("api")]
public sealed class AuthApiTests : IClassFixture<LibraryApiFactory>
{
    private static readonly Guid SeedUser = new("11111111-1111-1111-1111-111111111101");
    private readonly LibraryApiFactory _factory;

    public AuthApiTests(LibraryApiFactory factory) => _factory = factory;

    [IntegrationFact]
    public async Task Login_WithSeedDemoPassword_ReturnsUserWithoutPasswordHash()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = "an@example.com",
            Password = SeedData.DemoPassword
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(user);
        Assert.Equal(SeedUser, user!.Id);
        Assert.Equal("an@example.com", user.Email);

        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("passwordHash", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(SeedData.DemoPasswordHash, raw, StringComparison.Ordinal);
    }

    [IntegrationFact]
    public async Task Login_WrongPassword_ReturnsUnauthorizedGenericMessage()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = "an@example.com",
            Password = "Wrong@123"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal("Email hoặc mật khẩu không đúng.", error!.Error);
    }

    [IntegrationFact]
    public async Task AuthEndpoints_RequireApiKey()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = "an@example.com",
            Password = SeedData.DemoPassword
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Register_CreatesReaderWithNormalizedEmail_AndRejectsDuplicate()
    {
        var client = CreateClient();
        var email = $"New.Reader.{Guid.NewGuid():N}@Example.com";

        var response = await client.PostAsJsonAsync("/auth/register", new RegisterRequest
        {
            Name = "  Bạn Đọc Mới  ",
            Email = $"  {email}  ",
            Phone = "0901234567",
            Address = "Hà Nội",
            Password = "Reader@123"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created!.Id);
        Assert.Equal("Bạn Đọc Mới", created.Name);
        Assert.Equal(email.ToLowerInvariant(), created.Email);
        Assert.Equal("Reader", created.Role);
        Assert.Equal("0901234567", created.Phone);
        Assert.Equal("Hà Nội", created.Address);

        var login = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = email,
            Password = "Reader@123"
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var duplicate = await client.PostAsJsonAsync("/auth/register", new RegisterRequest
        {
            Name = "Trùng Email",
            Email = email.ToUpperInvariant(),
            Password = "Reader@123"
        });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [IntegrationFact]
    public async Task Register_WeakPassword_ReturnsBadRequest()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/auth/register", new RegisterRequest
        {
            Name = "Bạn Đọc",
            Email = $"weak.{Guid.NewGuid():N}@example.com",
            Password = "abcdefgh"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal("Mật khẩu phải gồm cả chữ và số.", error!.Error);
    }

    [IntegrationFact]
    public async Task ChangePassword_VerifiesCurrentPassword_AndUpdatesLogin()
    {
        var client = CreateClient();
        var user = await RegisterAsync(client);
        var userClient = CreateClient(user.Id);

        var noHeader = await client.PostAsJsonAsync("/auth/change-password", new ChangePasswordRequest
        {
            CurrentPassword = "Reader@123",
            NewPassword = "NewPass@456"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, noHeader.StatusCode);

        var wrongCurrent = await userClient.PostAsJsonAsync("/auth/change-password", new ChangePasswordRequest
        {
            CurrentPassword = "Wrong@123",
            NewPassword = "NewPass@456"
        });
        Assert.Equal(HttpStatusCode.BadRequest, wrongCurrent.StatusCode);

        var response = await userClient.PostAsJsonAsync("/auth/change-password", new ChangePasswordRequest
        {
            CurrentPassword = "Reader@123",
            NewPassword = "NewPass@456"
        });
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var oldLogin = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = user.Email,
            Password = "Reader@123"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);

        var newLogin = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = user.Email,
            Password = "NewPass@456"
        });
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [IntegrationFact]
    public async Task UpdateProfile_UpdatesOwnProfile_AndRejectsOtherCaller()
    {
        var client = CreateClient();
        var user = await RegisterAsync(client);
        var userClient = CreateClient(user.Id);

        var response = await userClient.PutAsJsonAsync($"/users/{user.Id}/profile", new UpdateProfileRequest
        {
            Name = "Tên Đã Cập Nhật",
            Phone = "0987654321",
            Address = "Đà Nẵng"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(updated);
        Assert.Equal("Tên Đã Cập Nhật", updated!.Name);
        Assert.Equal("0987654321", updated.Phone);
        Assert.Equal("Đà Nẵng", updated.Address);
        Assert.NotNull(updated.UpdatedAt);

        var otherClient = CreateClient(SeedUser);
        var forbidden = await otherClient.PutAsJsonAsync($"/users/{user.Id}/profile", new UpdateProfileRequest
        {
            Name = "Không Được Phép"
        });
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);

        var noHeader = await client.PutAsJsonAsync($"/users/{user.Id}/profile", new UpdateProfileRequest
        {
            Name = "Thiếu Header"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, noHeader.StatusCode);
    }

    [IntegrationFact]
    public async Task Login_InactiveUser_ReturnsUnauthorized()
    {
        var client = CreateClient();
        var user = await RegisterAsync(client);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            var entity = await db.Users.FirstAsync(u => u.Id == user.Id);
            entity.IsActive = false;
            await db.SaveChangesAsync();
        }

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest
        {
            Email = user.Email,
            Password = "Reader@123"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private HttpClient CreateClient(Guid? userId = null)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", "test-api-key");
        if (userId is not null)
        {
            client.DefaultRequestHeaders.Add("X-User-Id", userId.Value.ToString());
        }

        return client;
    }

    private static async Task<UserDto> RegisterAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/auth/register", new RegisterRequest
        {
            Name = "Bạn Đọc Test",
            Email = $"reader.{Guid.NewGuid():N}@example.com",
            Password = "Reader@123"
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<UserDto>())!;
    }

    private sealed record ApiError(string? Error);
}
