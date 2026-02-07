using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class Slider
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Baþlýk zorunludur")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Resim URL zorunludur")]
        public string ImageUrl { get; set; } = string.Empty;

        public string? ButtonText { get; set; }

        public string? ButtonUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Translations
        public ICollection<SliderTranslation> Translations { get; set; } = new List<SliderTranslation>();
    }
}
