using NotesApi.DTOs.Notes;
using NotesApi.Models;

namespace NotesApi.Services
{
	public interface ICommentService
	{
		Task<CommentResponseDto> CreateCommentAsync(CreateCommentRequestDto request, int noteId, int userId);

		Task<CommentResponseDto?> GetCommentByIdAsync(int commentId, int userId);

		Task<List<CommentResponseDto>> GetCommentsByNoteIdAsync(int noteId, int userId);

		Task<bool> DeleteCommentAsync(int commentId, int userId);
	}
}