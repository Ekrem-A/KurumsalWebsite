using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class SiteSettings
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Site adý zorunludur")]
        [StringLength(100)]
        public string SiteName { get; set; } = string.Empty;

        public string? Logo { get; set; }

        public string? Favicon { get; set; }

        [StringLength(500)]
        public string? MetaDescription { get; set; }

        [StringLength(500)]
        public string? MetaKeywords { get; set; }

        public string? FooterText { get; set; }

        public string? GoogleAnalyticsId { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Translations
        public ICollection<SiteSettingsTranslation> Translations { get; set; } = new List<SiteSettingsTranslation>();
    }
}
