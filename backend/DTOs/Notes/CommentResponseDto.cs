namespace NotesApi.DTOs.Notes
{
	public class CommentResponseDto
	{
		public int Id { get; set; }
		public string Text { get; set; } = null!;
		public DateTime CreatedAt { get; set; }
	}
}