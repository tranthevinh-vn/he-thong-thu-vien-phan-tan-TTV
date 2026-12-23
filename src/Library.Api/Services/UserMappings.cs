using Library.Contracts.Dtos;
using Library.Data.Entities;

namespace Library.Api.Services;

public static class UserMappings
{
    public static UserDto ToDto(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role,
        Phone = user.Phone,
        Address = user.Address,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}
