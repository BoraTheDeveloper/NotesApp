using NotesApi.DTOs.Notes;
using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _noteRepository;

    public NoteService(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }

    public async Task<NoteResponseDto?> CreateNoteAsync(CreateNoteRequestDto request, int userId)
    {
        // TODO: Implement note creation logic
        throw new NotImplementedException();
    }

    public async Task<List<NoteListItemDto>> GetUserNotesAsync(int userId)
    {
        // TODO: Implement get user notes logic
        throw new NotImplementedException();
    }

    public async Task<NoteResponseDto?> GetNoteByIdAsync(int noteId, int userId)
    {
        // TODO: Implement get note by ID with ownership validation
        throw new NotImplementedException();
    }

    public async Task<bool> UpdateNoteAsync(int noteId, UpdateNoteRequestDto request, int userId)
    {
        // TODO: Implement update note with ownership validation
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteNoteAsync(int noteId, int userId)
    {
        // TODO: Implement delete note with ownership validation
        throw new NotImplementedException();
    }
}
