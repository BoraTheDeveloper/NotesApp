using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.DTOs.Notes;
using NotesApi.Services;
using System.Security.Claims;

namespace NotesApi.Controllers;

[ApiController]
[Route("api/notes/{noteId}/[controller]")]
[Authorize] // ALL endpoints require authentication (JWT token)
public class CommentsController : ControllerBase
{
	private readonly ICommentService _commentService;

	public CommentsController(ICommentService commentService)
	{
		_commentService = commentService;
	}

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
	public async Task<IActionResult> CreateComment([FromBody] CreateCommentRequestDto request, [FromRoute] int noteId)
	{
		// Validate input (Data Annotations validation)
		if (!ModelState.IsValid)
		{
			return BadRequest(ModelState);
		}

		// Get userId from JWT claims
		var userId = GetCurrentUserId();

		// Create comment via service layer
		var comment = await _commentService.CreateCommentAsync(request, noteId, userId);

		return CreatedAtAction(nameof(GetCommentById), new { noteId = noteId, id = comment.Id }, comment);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> GetCommentById([FromRoute] int id)
	{
		// Get userId from JWT claims
		var userId = GetCurrentUserId();

		// Retrieve comment via service layer
		var comment = await _commentService.GetCommentByIdAsync(id, userId);

		if (comment == null)
			return NotFound();

		return Ok(comment);
	}

	[HttpGet]
	public async Task<IActionResult> GetCommentsByNoteId([FromRoute] int noteId)
	{
		// Get userId from JWT claims
		var userId = GetCurrentUserId();

		// Retrieve comments via service layer
		var comments = await _commentService.GetCommentsByNoteIdAsync(noteId, userId);

		return Ok(comments);
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> DeleteComment([FromRoute] int id)
	{
		var userId = GetCurrentUserId();

		var result = await _commentService.DeleteCommentAsync(id, userId);

		if (!result)
			return NotFound();

		return NoContent();
	}

}