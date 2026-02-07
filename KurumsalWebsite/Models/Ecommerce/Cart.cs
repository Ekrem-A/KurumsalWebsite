using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class Cart
    {
        public int Id { get; set; }

        // For logged in users
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        // For guest users
        [StringLength(100)]
        public string? SessionId { get; set; }

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);

        [NotMapped]
        public int TotalItems => Items.Sum(i => i.Quantity);
    }
}
