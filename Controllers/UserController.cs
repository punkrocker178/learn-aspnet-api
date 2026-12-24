using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Linq;
using DemoAspNet.Models;
using DemoAspNet.Services;
using System.Security.Claims;

namespace DemoAspNet.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly TokenService _tokenService;
    private static readonly List<User> _users = new List<User>
    {
        new User { Username = "testuser", Password = "password123" }
    };

    public UserController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User user)
    {
        var existingUser = _users.SingleOrDefault(u => u.Username == user.Username && u.Password == user.Password);
        if (existingUser == null)
        {
            return Unauthorized("Invalid credentials");
        }

        var token = _tokenService.GenerateToken(user.Username);
        return Ok(new { Token = token });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult GetMe()
    {
        var username = User.Identity?.Name;
        var existingUser = _users.SingleOrDefault(u => u.Username == username);
        if (existingUser == null)
        {
            return NotFound();
        }

        return Ok(existingUser);
    }
}
