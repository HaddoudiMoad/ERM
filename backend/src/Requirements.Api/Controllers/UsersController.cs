using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController(IApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<UserResponse>> GetAll(CancellationToken cancellationToken) =>
        await db.Users
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .Select(x => new UserResponse(x.Id, x.FullName, x.Email, x.Role))
            .ToListAsync(cancellationToken);
}
