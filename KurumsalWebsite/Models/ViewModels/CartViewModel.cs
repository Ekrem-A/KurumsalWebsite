namespace KurumsalWebsite.Models.ViewModels
{
    public class CartViewModel
    {
        public Cart? Cart { get; set; }
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal SubTotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool FreeShipping { get; set; }
        public decimal FreeShippingThreshold { get; set; } = 1000m; // 1000 TL ustu ucretsiz kargo
    }

    public class CartItemViewModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public string? ProductSlug { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsInStock { get; set; }
        public int StockQuantity { get; set; }
    }
}
