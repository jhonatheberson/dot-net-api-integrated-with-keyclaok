using Application.DTOs;
using Domain.Entities;

namespace Application.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            return new UserDto
            {
                Id = user.Id,
                KeycloakId = user.KeycloakId,
                Email = user.Email,
                Name = user.Name,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public static IEnumerable<UserDto> ToDto(IEnumerable<User> users)
        {
            return users.Select(ToDto).ToList();
        }
    }
}
