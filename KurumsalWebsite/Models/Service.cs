using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adý zorunludur")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açýklama zorunludur")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public string? Icon { get; set; } // Font Awesome icon class

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Translations
        public ICollection<ServiceTranslation> Translations { get; set; } = new List<ServiceTranslation>();
    }
}
