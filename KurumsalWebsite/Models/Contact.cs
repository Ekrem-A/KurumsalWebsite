using System.ComponentModel.DataAnnotations;

namespace KurumsalWebsite.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Adres zorunludur")]
        [StringLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarasý giriniz")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        public string? Email { get; set; }

        public string? WorkingHours { get; set; }

        public string? GoogleMapsEmbed { get; set; }

        public string? Facebook { get; set; }

        public string? Twitter { get; set; }

        public string? Instagram { get; set; }

        public string? LinkedIn { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
