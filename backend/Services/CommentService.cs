using NotesApi.DTOs.Notes;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public class CommentService : ICommentService
{
	private readonly ICommentRepository _commentRepository;
	// new changes - inject INoteRepository to validate note ownership
	private readonly INoteRepository _noteRepository;

	public CommentService(ICommentRepository commentRepository, INoteRepository noteRepository)
	{
		_commentRepository = commentRepository;
		_noteRepository = noteRepository;
	}

	public async Task<CommentResponseDto> CreateCommentAsync(CreateCommentRequestDto request, int noteId, int userId)
	{
		// new changes - validate that note exists and belongs to user
		var note = await _noteRepository.GetByIdAsync(noteId);
		if (note == null || note.UserId != userId)
		{
			throw new UnauthorizedAccessException("Note not found or access denied");
		}

		var comment = new Comment
		{
			NoteId = noteId,
			UserId = userId,
			Text = request.Text
		};

		var commentId = await _commentRepository.CreateAsync(comment);

		return new CommentResponseDto
		{
			Id = commentId,
			Text = request.Text,
			CreatedAt = DateTime.UtcNow
		};
	}

	public async Task<CommentResponseDto?> GetCommentByIdAsync(int commentId, int userId)
	{
		var comment = await _commentRepository.GetByIdAsync(commentId);

		if (comment == null)
			return null;

		return new CommentResponseDto
		{
			Id = comment.Id,
			Text = comment.Text,
			CreatedAt = comment.CreatedAt
		};
	}

	public async Task<List<CommentResponseDto>> GetCommentsByNoteIdAsync(int noteId, int userId)
	{
		// new changes - validate that note exists and belongs to user
		var note = await _noteRepository.GetByIdAsync(noteId);
		if (note == null || note.UserId != userId)
		{
			return new List<CommentResponseDto>();
		}

		var comments = await _commentRepository.GetAllByNoteIdAsync(noteId);

		return comments.Select(comment => new CommentResponseDto
		{
			Id = comment.Id,
			Text = comment.Text,
			CreatedAt = comment.CreatedAt
		}).ToList();
	}

	public async Task<bool> DeleteCommentAsync(int commentId, int userId)
	{
		var comment = await _commentRepository.GetByIdAsync(commentId);
		if (comment == null || comment.UserId != userId)
			return false;

		return await _commentRepository.DeleteAsync(commentId);
	}
}