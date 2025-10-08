using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.Notes
{
    public class UpdateNoteRequestDto
    {
        [StringLength(255)]
        public string? Title { get; set; }
        [StringLength(10000)]
        public string? Contents { get; set; }
    }
}
