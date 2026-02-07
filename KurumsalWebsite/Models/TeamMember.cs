using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class TeamMember
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pozisyon zorunludur")]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Bio { get; set; }

        public string? ImageUrl { get; set; }

        public string? LinkedIn { get; set; }

        public string? Twitter { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Translations
        public ICollection<TeamMemberTranslation> Translations { get; set; } = new List<TeamMemberTranslation>();
    }
}
