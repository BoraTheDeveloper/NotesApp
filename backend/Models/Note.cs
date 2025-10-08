namespace NotesApi.Models
{
	public class Note
	{
		public int Id { get; set; }
		public int UserId { get; set; }
		public string Title { get; set; } = null!;
		public string? Contents { get; set; }
		public DateTime CreatedAt { get; set; }
		public DateTime? UpdatedAt { get; set; }
	}
}