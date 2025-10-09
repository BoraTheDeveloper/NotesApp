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

    public async Task<NoteResponseDto> CreateNoteAsync(CreateNoteRequestDto request, int userId)
    {
        // Create Note object
        var note = new Note
        {
            UserId = userId,
            Title = request.Title,
            Contents = request.Contents ?? string.Empty
        };

        // Save to database and get new note ID
        var noteId = await _noteRepository.CreateAsync(note);

        // Return DTO with created note data
        return new NoteResponseDto
        {
            Id = noteId,
            Title = request.Title,
            Contents = request.Contents,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };
    }

    public async Task<List<NoteListItemDto>> GetUserNotesAsync(
        int userId,
        string? search = null,
        string? sortBy = null,
        string? order = null,
        int? page = null,
        int? pageSize = null)
    {
        // Fetch notes for the user with optional filtering/sorting/pagination
        var notes = await _noteRepository.GetAllByUserIdAsync(userId, search, sortBy, order, page, pageSize);

        // Transform List<Note> to List<NoteListItemDto> using LINQ Select
        return notes.Select(note => new NoteListItemDto
        {
            Id = note.Id,
            Title = note.Title,
            CreatedAt = note.CreatedAt
        }).ToList();
    }

    public async Task<NoteResponseDto?> GetNoteByIdAsync(int noteId, int userId)
    {
        // Get note by ID
        var note = await _noteRepository.GetByIdAsync(noteId);

        // Check if note exists and belongs to user
        if (note == null || note.UserId != userId)
        {
            return null; // Note not found or does not belong to user
        }

        // Transform Note to NoteResponseDto
        return new NoteResponseDto
        {
            Id = note.Id,
            Title = note.Title,
            Contents = note.Contents,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt
        };
    }

    public async Task<bool> UpdateNoteAsync(int noteId, UpdateNoteRequestDto request, int userId)
    {
        // Get note by ID
        var note = await _noteRepository.GetByIdAsync(noteId);

        // Check ownership
        if (note == null || note.UserId != userId)
        {
            return false; // Note not found or unauthorized
        }

        // Update only the properties that were provided (partial update)
        if (request.Title != null)
        {
            note.Title = request.Title;
        }

        if (request.Contents != null)
        {
            note.Contents = request.Contents;
        }

        // Always update the timestamp
        note.UpdatedAt = DateTime.UtcNow;

        // Save changes to database
        return await _noteRepository.UpdateAsync(note);
    }

    public async Task<bool> DeleteNoteAsync(int noteId, int userId)
    {
        // Get note by ID
        var note = await _noteRepository.GetByIdAsync(noteId);

        // Check ownership
        if (note == null || note.UserId != userId)
        {
            return false; // Note not found or unauthorized
        }

        // Delete note from database
        return await _noteRepository.DeleteAsync(noteId);
    }
}
