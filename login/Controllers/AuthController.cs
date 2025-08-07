using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;
using login.Models;
using login.Services;

namespace login.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private static List<User> Users = new(); // In-memory store
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        if (Users.Any(u => u.Username == dto.Username))
            return BadRequest("User already exists.");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role // Set role from DTO
        };

        Users.Add(user);
        return Ok("User registered.");
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = Users.SingleOrDefault(u => u.Username == dto.Username);
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials.");

        var token = _tokenService.CreateToken(user);
        return Ok(new { token });
    }
}
