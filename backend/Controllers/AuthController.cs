using System.Net;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs.Auth;
using NotesApi.Services;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    // Dependency Injection: Need IAuthService to call business logic
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        // Validate input (Data Annotations validation)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // 400 Bad Request with validation errors
        }

        // Call service layer
        var response = await _authService.RegisterAsync(request);

        // Check if registration was successful
        if (!response.Success)
        {
            return BadRequest(response); // 400 Bad Request (e.g., username already exists)
        }

        // Return success response
        return Ok(response); // 200 OK with AuthResponseDto
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        // Validate input (Data Annotations validation)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // 400 Bad Request with validation errors
        }

        // Call service layer to attempt login
        // Response and token because LoginAsync returns (AuthResponseDto, string?)
        var (response, token) = await _authService.LoginAsync(request);

        // If login fails, return Unauthorized(response) - 401
        if (!response.Success)
        {
            return Unauthorized(response); // 401 Unauthorized with error message
        }

        // Set HttpOnly cookie with JWT token
        // use token! because token is nullable (string?)
        Response.Cookies.Append("token", token!, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // Set to true in production (HTTPS)
            SameSite = SameSiteMode.Strict,
            MaxAge = TimeSpan.FromHours(1)
        });

        // If login succeeds, return Ok(response) - 200 OK
        return Ok(response); // 200 OK with AuthResponseDto
    }


    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Delete the authentication cookie
        Response.Cookies.Delete("token");

        // Return success message
        return Ok(new { Message = "Logged out successfully" });
    }
}
