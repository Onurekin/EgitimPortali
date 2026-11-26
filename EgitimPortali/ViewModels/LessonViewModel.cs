using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EgitimPortali.ViewModels
{
    public class LessonViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ders adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ders Adı")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Ders İçeriği")]
        public string? Content { get; set; }

        [Range(1, 1000)]
        [Display(Name = "Ders Sırası")]
        public int DisplayOrder { get; set; } = 1;

        [Range(1, int.MaxValue, ErrorMessage = "Kurs seçiniz.")]
        [Display(Name = "Bağlı Kurs")]
        public int CourseId { get; set; }

        public List<SelectListItem> Courses { get; set; }
            = new List<SelectListItem>();
    }
}