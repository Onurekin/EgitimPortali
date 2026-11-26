using System.ComponentModel.DataAnnotations;

namespace EgitimPortali.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}