using NotesApi.Models;

namespace NotesApi.Repositories
{
	public interface ICommentRepository
	{
		Task<Comment?> GetByIdAsync(int id);

		Task<List<Comment>> GetAllByNoteIdAsync(int noteId);

		Task<int> CreateAsync(Comment comment);

		Task<bool> DeleteAsync(int id);
	}
}