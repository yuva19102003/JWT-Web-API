using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IJwtService _jwtService;

    public AuthController(IUserService userService, IJwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userService.Authenticate(request.Username, request.Password);
        if (user == null) return Unauthorized("Invalid credentials");

        var token = _jwtService.GenerateToken(user);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        RefreshTokenStore.Tokens[refreshToken] = user.Username;

        return Ok(new { accessToken = token, refreshToken });
    }

    [HttpPost("refresh")]
    public IActionResult Refresh([FromBody] RefreshRequest request)
    {
        if (!RefreshTokenStore.Tokens.TryGetValue(request.RefreshToken, out var username))
            return Unauthorized("Invalid refresh token");

        var user = _userService.Authenticate(username, null);
        if (user == null) return Unauthorized();

        var token = _jwtService.GenerateToken(user);
        return Ok(new { accessToken = token });
    }
}

public record LoginRequest(string Username, string Password);
public record RefreshRequest(string RefreshToken);
