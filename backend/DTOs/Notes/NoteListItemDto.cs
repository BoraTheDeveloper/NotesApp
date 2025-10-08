namespace NotesApi.DTOs.Notes
{
    public class NoteListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}