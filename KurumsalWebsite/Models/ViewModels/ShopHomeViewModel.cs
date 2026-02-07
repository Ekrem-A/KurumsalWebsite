namespace KurumsalWebsite.Models.ViewModels
{
    public class ShopHomeViewModel
    {
        public List<Slider> Sliders { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Brand> Brands { get; set; } = new();
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Product> NewArrivals { get; set; } = new();
        public List<Product> BestSellers { get; set; } = new();
        public SiteSettings? SiteSettings { get; set; }
    }
}
