using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class TeamMemberTranslation
    {
        public int Id { get; set; }

        [Required]
        public int TeamMemberId { get; set; }

        [ForeignKey("TeamMemberId")]
        public TeamMember? TeamMember { get; set; }

        [Required]
        public int LanguageId { get; set; }

        [ForeignKey("LanguageId")]
        public Language? Language { get; set; }

        [Required]
        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Bio { get; set; }
    }
}
