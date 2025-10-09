using NotesApi.Models;

namespace NotesApi.Repositories
{
    public interface INoteRepository
    {
        Task<Note?> GetByIdAsync(int id);

        // Returns notes for a user with optional search (title), sorting, and pagination
        Task<List<Note>> GetAllByUserIdAsync(
            int userId,
            string? search = null,
            string? sortBy = null,
            string? order = null,
            int? page = null,
            int? pageSize = null);

        Task<int> CreateAsync(Note note);

        Task<bool> UpdateAsync(Note note);

        Task<bool> DeleteAsync(int id);
    }
}
