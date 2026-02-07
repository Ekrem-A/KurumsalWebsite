using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class SliderTranslation
    {
        public int Id { get; set; }

        [Required]
        public int SliderId { get; set; }

        [ForeignKey("SliderId")]
        public Slider? Slider { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        public string? ButtonText { get; set; }
    }
}
