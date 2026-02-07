using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalWebsite.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string OrderNumber { get; set; } = string.Empty; // ORD-20240101-001

        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        // Customer Info
        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string CustomerPhone { get; set; } = string.Empty;

        // Shipping Address
        [Required]
        [StringLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ShippingCity { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ShippingDistrict { get; set; }

        [StringLength(20)]
        public string? ShippingPostalCode { get; set; }

        // Billing Address (if different)
        public bool BillingSameAsShipping { get; set; } = true;

        [StringLength(500)]
        public string? BillingAddress { get; set; }

        [StringLength(100)]
        public string? BillingCity { get; set; }

        // Order Items
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        // Amounts
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // Status
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        [StringLength(50)]
        public string? PaymentMethod { get; set; } // CreditCard, BankTransfer, CashOnDelivery

        [StringLength(100)]
        public string? PaymentTransactionId { get; set; }

        // Shipping
        [StringLength(50)]
        public string? ShippingMethod { get; set; }

        [StringLength(100)]
        public string? TrackingNumber { get; set; }

        public DateTime? ShippedAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        // Notes
        [StringLength(1000)]
        public string? CustomerNote { get; set; }

        [StringLength(1000)]
        public string? AdminNote { get; set; }

        // Dates
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }

    public enum OrderStatus
    {
        Pending = 0,        // Beklemede
        Confirmed = 1,      // Onaylandi
        Processing = 2,     // Hazirlaniyor
        Shipped = 3,        // Kargoya Verildi
        Delivered = 4,      // Teslim Edildi
        Cancelled = 5,      // Iptal Edildi
        Returned = 6        // Iade Edildi
    }

    public enum PaymentStatus
    {
        Pending = 0,        // Beklemede
        Paid = 1,           // Odendi
        Failed = 2,         // Basarisiz
        Refunded = 3        // Iade Edildi
    }
}
