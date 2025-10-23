namespace NotesApi.Models;

public class Comment
{
	public int Id { get; set; }
	public int NoteId { get; set; }
	public int UserId { get; set; }
	public string Text { get; set; } = null!;
	public DateTime CreatedAt { get; set; }
}