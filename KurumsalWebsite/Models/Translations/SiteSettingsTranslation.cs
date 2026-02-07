using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class SiteSettingsTranslation
    {
        public int Id { get; set; }

        [Required]
        public int SiteSettingsId { get; set; }

        [ForeignKey("SiteSettingsId")]
        public SiteSettings? SiteSettings { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }

        [Required]
        [StringLength(100)]
        public string SiteName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? MetaDescription { get; set; }

        [StringLength(500)]
        public string? MetaKeywords { get; set; }

        public string? FooterText { get; set; }
    }
}
