using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using lab13.Models;
using lab13.Services;

namespace lab13.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;
    private readonly string _secretKey;

    public AuthController(UserService userService)
    {
        _userService = userService;
        _secretKey = "your_super_secret_key_that_is_at_least_32_characters_long";
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        if (string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
        {
            return BadRequest("Username and password are required");
        }

        var user = _userService.GetUser(loginRequest.Username, loginRequest.Password);
        if (user == null)
        {
            return Unauthorized("Invalid username or password");
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        var response = new LoginResponse
        {
            Token = tokenString,
            Username = user.Username,
            Role = user.Role,
            Expires = tokenDescriptor.Expires.Value
        };

        return Ok(response);
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] User user)
    {
        // В реальном приложении здесь была бы логика регистрации
        // с хешированием пароля и сохранением в БД
        return Ok(new { message = "Registration endpoint - not implemented in this demo" });
    }
}