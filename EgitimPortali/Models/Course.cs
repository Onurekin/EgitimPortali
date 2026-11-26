using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EgitimPortali.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kurs adı zorunludur.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 1000000)]
        public decimal Price { get; set; }

        public bool IsPublished { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<Lesson> Lessons { get; set; }
            = new List<Lesson>();
    }
}