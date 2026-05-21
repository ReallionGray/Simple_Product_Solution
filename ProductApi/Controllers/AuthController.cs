using Microsoft.AspNetCore.Mvc;
using ProductApi.Services;

namespace ProductApi.Controllers;

public sealed class AuthRequest
{
    public required string Username { get; init; }
    public required string Password { get; init; }
}

public sealed class AuthResponse
{
    public string Token { get; init; } = string.Empty;
    public string TokenType { get; init; } = "Bearer";
}

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtTokenService;

    public AuthController(IJwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] AuthRequest request)
    {
        if (!IsValidUser(request.Username, request.Password))
        {
            return Unauthorized(new { message = "Invalid credentials." });
        }

        var token = _jwtTokenService.GenerateToken(request.Username);
        return Ok(new AuthResponse { Token = token });
    }

    private static bool IsValidUser(string username, string password)
    {
        return string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase)
               && password == "P@ssw0rd";
    }
}
