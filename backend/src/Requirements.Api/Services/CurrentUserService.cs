using System.Security.Claims;
using Requirements.Application.Abstractions;
using Requirements.Domain.Enums;

namespace Requirements.Api.Services;

public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Email => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);

    public UserRole? Role
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
            return Enum.TryParse<UserRole>(value, out var role) ? role : null;
        }
    }
}
