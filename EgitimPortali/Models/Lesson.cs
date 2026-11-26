using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Content { get; set; }

        [Range(1, 1000)]
        public int DisplayOrder { get; set; } = 1;

        public int CourseId { get; set; }

        public Course Course { get; set; } = null!;
    }
}