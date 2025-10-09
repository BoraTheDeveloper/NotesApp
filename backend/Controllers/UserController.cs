using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs.Auth;
using System.Security.Claims;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/user")]
[Authorize]
public class UserController : ControllerBase
{
    [HttpGet]
    public IActionResult GetCurrentUser()
    {
        // Extract user info from JWT claims set during authentication
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        var nameClaim = User.FindFirst(ClaimTypes.Name);
        if (idClaim == null || nameClaim == null)
        {
            return Unauthorized();
        }

        var dto = new UserDto
        {
            Id = int.Parse(idClaim.Value),
            Username = nameClaim.Value
        };
        return Ok(dto);
    }
}
