using NotesApi.DTOs.Notes;

namespace NotesApi.Services;

public interface INoteService
{
    Task<NoteResponseDto?> CreateNoteAsync(CreateNoteRequestDto request, int userId);
    Task<List<NoteListItemDto>> GetUserNotesAsync(int userId);
    Task<NoteResponseDto?> GetNoteByIdAsync(int noteId, int userId);
    Task<bool> UpdateNoteAsync(int noteId, UpdateNoteRequestDto request, int userId);
    Task<bool> DeleteNoteAsync(int noteId, int userId);
}
