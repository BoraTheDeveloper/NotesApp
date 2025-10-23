using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs.Notes;
using NotesApi.Services;
using System.Security.Claims;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // ALL endpoints require authentication (JWT token)
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    // ============================================
    // HELPER METHOD - Extract UserId from JWT
    // ============================================
    private int GetCurrentUserId()
    {
        // Extract user ID from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return int.Parse(userIdClaim.Value);
    }


    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequestDto request)
    {
        // Validate input (Data Annotations validation)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Get userId from JWT claims
        var userId = GetCurrentUserId();

        // Create note via service layer
        var note = await _noteService.CreateNoteAsync(request, userId);

        // Return 201 Created with location header pointing to GetNoteById
        return CreatedAtAction(nameof(GetNoteById), new { id = note.Id }, note);
    }


    [HttpGet]
    public async Task<IActionResult> GetAllNotes(
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] string? order,
        [FromQuery] int? page,
        [FromQuery] int? pageSize)
    {
        // Get userId from JWT claims
        var userId = GetCurrentUserId();

        // Normalize/validate incoming params
        var q = string.IsNullOrWhiteSpace(search) ? null : search;
        var s = sortBy?.ToLower() switch
        {
            "title" => "title",
            "updatedat" => "updatedAt",
            _ => "createdAt" // default
        };
        var dir = (order?.ToLower() == "asc") ? "asc" : "desc";
        var p = (page.HasValue && page.Value > 0) ? page : null;
        var ps = (pageSize.HasValue && pageSize.Value > 0) ? pageSize : null;

        // Get notes with optional filtering, sorting and pagination.
        var notes = await _noteService.GetUserNotesAsync(userId, q, s, dir, p, ps);

        // Return list of notes
        return Ok(notes);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetNoteById([FromRoute] int id) // or just GetNoteById(int id)
    {
        // Get userId from JWT claims
        var userId = GetCurrentUserId();

        // Call _noteService.GetNoteByIdAsync(id, userId)
        var note = await _noteService.GetNoteByIdAsync(id, userId);

        // If note is null (not found or doesn't belong to user), return NotFound() - 404
        if (note == null)
        {
            return NotFound(); // 404 Not Found
        }

        // Return Ok(note) - 200 OK
        return Ok(note);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote([FromRoute] int id, [FromBody] UpdateNoteRequestDto request)
    {
        // Validate input (Data Annotations validation)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Get userId from JWT claims
        var userId = GetCurrentUserId();

        // Attempt to update the note
        var result = await _noteService.UpdateNoteAsync(id, request, userId);

        // If not found or unauthorized, return 404
        if (!result)
        {
            return NotFound();
        }

        return NoContent(); // 204 No Content
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote([FromRoute] int id)
    {
        // Get userId from JWT claims
        var userId = GetCurrentUserId();

        // Attempt to delete the note
        var result = await _noteService.DeleteNoteAsync(id, userId);

        // If not found or unauthorized, return 404
        if (!result)
        {
            return NotFound();
        }

        return NoContent(); // 204 No Content
    }
}
