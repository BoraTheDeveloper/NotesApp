using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.Notes
{
    public class CreateNoteRequestDto
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = null!;

        [StringLength(10000)]
        public string? Contents { get; set; }
    }
}
