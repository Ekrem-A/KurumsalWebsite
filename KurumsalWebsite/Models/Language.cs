using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class Language
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty; // tr, en, de, fr

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty; // Turkce, English, Deutsch

        [StringLength(50)]
        public string? NativeName { get; set; } // Turkce, English, Deutsch

        public string? FlagIcon { get; set; } // flag-tr, flag-en

        public bool IsDefault { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }
    }
}
