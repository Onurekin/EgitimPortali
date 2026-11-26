using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EgitimPortali.ViewModels
{
    public class CourseViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kurs adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Kurs Adı")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        [Display(Name = "Fiyat")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Yayında")]
        public bool IsPublished { get; set; }

        public List<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();
    }
}