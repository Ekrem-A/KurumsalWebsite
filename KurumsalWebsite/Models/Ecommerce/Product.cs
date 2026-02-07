using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Urun adi zorunludur")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? SKU { get; set; } // Stock Keeping Unit

        [Required(ErrorMessage = "Kisa aciklama zorunludur")]
        [StringLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        public string? FullDescription { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; } // For discount display

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; } // Purchase cost

        public int StockQuantity { get; set; }

        public int MinStockQuantity { get; set; } = 5; // Low stock warning

        public bool TrackInventory { get; set; } = true;

        public bool AllowOutOfStockOrders { get; set; } = false;

        // Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Brand
        public int? BrandId { get; set; }
        public Brand? Brand { get; set; }

        // Images
        public string? MainImageUrl { get; set; }

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

        // Specifications
        public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();

        // Status
        public bool IsActive { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        public bool IsNewArrival { get; set; } = false;

        public bool IsBestSeller { get; set; } = false;

        // SEO
        [StringLength(200)]
        public string? MetaTitle { get; set; }

        [StringLength(500)]
        public string? MetaDescription { get; set; }

        [StringLength(200)]
        public string? Slug { get; set; }

        // Stats
        public int ViewCount { get; set; }

        public int SoldCount { get; set; }

        // Dates
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Translations
        public ICollection<ProductTranslation> Translations { get; set; } = new List<ProductTranslation>();

        // Calculated properties
        [NotMapped]
        public bool IsInStock => !TrackInventory || StockQuantity > 0;

        [NotMapped]
        public bool IsLowStock => TrackInventory && StockQuantity <= MinStockQuantity && StockQuantity > 0;

        [NotMapped]
        public decimal? DiscountPercentage => OldPrice.HasValue && OldPrice > Price
            ? Math.Round((1 - (Price / OldPrice.Value)) * 100, 0)
            : null;
    }
}
