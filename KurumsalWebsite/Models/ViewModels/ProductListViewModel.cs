namespace KurumsalWebsite.Models.ViewModels
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        
        // Filters
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        
        // Pagination
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalProducts { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalProducts / PageSize);
        
        // Current Category/Brand
        public Category? CurrentCategory { get; set; }
        public Brand? CurrentBrand { get; set; }
    }
}
