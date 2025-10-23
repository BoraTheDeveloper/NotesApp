using NotesApi.DTOs.Notes;

namespace NotesApi.Services;

public interface INoteService
{
    Task<NoteResponseDto> CreateNoteAsync(CreateNoteRequestDto request, int userId);

    // Optional search (title), sorting and pagination
    Task<List<NoteListItemDto>> GetUserNotesAsync(
        int userId,
        string? search = null,
        string? sortBy = null,
        string? order = null,
        int? page = null,
        int? pageSize = null);
    Task<NoteResponseDto?> GetNoteByIdAsync(int noteId, int userId);
    Task<bool> UpdateNoteAsync(int noteId, UpdateNoteRequestDto request, int userId);
    Task<bool> DeleteNoteAsync(int noteId, int userId);
}
