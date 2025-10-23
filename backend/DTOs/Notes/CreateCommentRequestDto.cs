using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.Notes
{
	public class CreateCommentRequestDto
	{
		[Required]
		[StringLength(10000)]
		public string Text { get; set; } = null!;
	}
}