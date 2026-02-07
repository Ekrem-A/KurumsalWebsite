using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class AboutUsTranslation
    {
        public int Id { get; set; }

        [Required]
        public int AboutUsId { get; set; }

        [ForeignKey("AboutUsId")]
        public AboutUs? AboutUs { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string? Mission { get; set; }

        public string? Vision { get; set; }
    }
}
