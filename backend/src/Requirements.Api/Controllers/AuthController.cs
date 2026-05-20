using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Requirements.Application;
using Requirements.Application.Abstractions;

namespace Requirements.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken) =>
        authService.LoginAsync(request, cancellationToken);

    [AllowAnonymous]
    [HttpPost("register")]
    public Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken) =>
        authService.RegisterAsync(request, cancellationToken);
}
