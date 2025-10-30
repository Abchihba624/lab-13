using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lab13.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    // Доступно всем (даже неаутентифицированным пользователям)
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult PublicInfo()
    {
        return Ok(new { message = "Это публичная информация, доступная всем" });
    }

    // Требует аутентификации, но любой роли
    [HttpGet("protected")]
    [Authorize]
    public IActionResult ProtectedInfo()
    {
        var username = User.Identity.Name;
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        return Ok(new
        {
            message = "Это защищенная информация",
            username = username,
            role = role
        });
    }

    // Только для пользователей с ролью Admin
    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        return Ok(new { message = "Это информация только для администраторов" });
    }

    // Только для пользователей с ролью Admin или Manager
    [HttpGet("management")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult ManagementInfo()
    {
        return Ok(new { message = "Это информация для администраторов и менеджеров" });
    }

    // Использование политики авторизации
    [HttpGet("policy-based")]
    [Authorize(Policy = "AdminOrManager")]
    public IActionResult PolicyBased()
    {
        return Ok(new { message = "Доступ через политику авторизации" });
    }
}