using Requirements.Domain.Enums;

namespace Requirements.Application.Abstractions;

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    UserRole? Role { get; }
}

public interface IJwtTokenService
{
    string CreateToken(Guid userId, string email, UserRole role);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
