using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class ProductSpecification
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty; // CPU Hizi, RAM Kapasitesi, etc.

        [Required]
        [StringLength(200)]
        public string Value { get; set; } = string.Empty; // 3.6 GHz, 16 GB, etc.

        public int DisplayOrder { get; set; }
    }
}
