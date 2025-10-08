using NotesApi.Models;

namespace NotesApi.Repositories
{
    public interface INoteRepository
    {
        Task<Note?> GetByIdAsync(int id);

        Task<List<Note>> GetAllByUserIdAsync(int userId);

        Task<int> CreateAsync(Note note);

        Task<bool> UpdateAsync(Note note);

        Task<bool> DeleteAsync(int id);
    }
}
