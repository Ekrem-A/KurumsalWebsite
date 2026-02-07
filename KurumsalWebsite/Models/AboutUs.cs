using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class AboutUs
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Baþlýk zorunludur")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ýçerik zorunludur")]
        public string Content { get; set; } = string.Empty;

        public string? Mission { get; set; }

        public string? Vision { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Translations
        public ICollection<AboutUsTranslation> Translations { get; set; } = new List<AboutUsTranslation>();
    }
}
