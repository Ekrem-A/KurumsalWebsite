using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync(string languageCode, int? categoryId = null, int? brandId = null, string? search = null, string? sortBy = null, int page = 1, int pageSize = 12);
        Task<int> GetProductCountAsync(int? categoryId = null, int? brandId = null, string? search = null);
        Task<Product?> GetProductByIdAsync(int id, string languageCode);
        Task<Product?> GetProductBySlugAsync(string slug, string languageCode);
        Task<List<Product>> GetFeaturedProductsAsync(string languageCode, int count = 8);
        Task<List<Product>> GetNewArrivalsAsync(string languageCode, int count = 8);
        Task<List<Product>> GetBestSellersAsync(string languageCode, int count = 8);
        Task<List<Product>> GetRelatedProductsAsync(int productId, string languageCode, int count = 4);
        Task<List<Category>> GetCategoriesAsync(string languageCode);
        Task<Category?> GetCategoryByIdAsync(int id, string languageCode);
        Task<List<Brand>> GetActiveBrandsAsync();
        Task IncrementViewCountAsync(int productId);
    }

    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILanguageService _languageService;

        public ProductService(ApplicationDbContext context, ILanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }

        public async Task<List<Product>> GetProductsAsync(string languageCode, int? categoryId = null, int? brandId = null, string? search = null, string? sortBy = null, int page = 1, int pageSize = 12)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var query = _context.Products
                .Where(p => p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .AsQueryable();

            // Filter by category
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Filter by brand
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(p => 
                    p.Name.ToLower().Contains(search) ||
                    p.ShortDescription.ToLower().Contains(search) ||
                    (p.SKU != null && p.SKU.ToLower().Contains(search)));
            }

            // Sort
            query = sortBy?.ToLower() switch
            {
                "price-asc" => query.OrderBy(p => p.Price),
                "price-desc" => query.OrderByDescending(p => p.Price),
                "name" => query.OrderBy(p => p.Name),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                "popular" => query.OrderByDescending(p => p.ViewCount),
                "bestseller" => query.OrderByDescending(p => p.SoldCount),
                _ => query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt)
            };

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ApplyTranslations(products);
            return products;
        }

        public async Task<int> GetProductCountAsync(int? categoryId = null, int? brandId = null, string? search = null)
        {
            var query = _context.Products.Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandId == brandId.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(p => 
                    p.Name.ToLower().Contains(search) ||
                    p.ShortDescription.ToLower().Contains(search));
            }

            return await query.CountAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id, string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .Include(p => p.Specifications.OrderBy(s => s.DisplayOrder))
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product != null)
                ApplyTranslation(product);

            return product;
        }

        public async Task<Product?> GetProductBySlugAsync(string slug, string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Images.OrderBy(i => i.DisplayOrder))
                .Include(p => p.Specifications.OrderBy(s => s.DisplayOrder))
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .FirstOrDefaultAsync(p => p.Slug == slug && p.IsActive);

            if (product != null)
                ApplyTranslation(product);

            return product;
        }

        public async Task<List<Product>> GetFeaturedProductsAsync(string languageCode, int count = 8)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var products = await _context.Products
                .Where(p => p.IsActive && p.IsFeatured)
                .Include(p => p.Brand)
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();

            ApplyTranslations(products);
            return products;
        }

        public async Task<List<Product>> GetNewArrivalsAsync(string languageCode, int count = 8)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var products = await _context.Products
                .Where(p => p.IsActive && p.IsNewArrival)
                .Include(p => p.Brand)
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();

            ApplyTranslations(products);
            return products;
        }

        public async Task<List<Product>> GetBestSellersAsync(string languageCode, int count = 8)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var products = await _context.Products
                .Where(p => p.IsActive && p.IsBestSeller)
                .Include(p => p.Brand)
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .OrderByDescending(p => p.SoldCount)
                .Take(count)
                .ToListAsync();

            ApplyTranslations(products);
            return products;
        }

        public async Task<List<Product>> GetRelatedProductsAsync(int productId, string languageCode, int count = 4)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return new List<Product>();

            var products = await _context.Products
                .Where(p => p.IsActive && p.Id != productId && p.CategoryId == product.CategoryId)
                .Include(p => p.Brand)
                .Include(p => p.Translations.Where(t => t.LanguageId == languageId))
                .OrderByDescending(p => p.IsFeatured)
                .Take(count)
                .ToListAsync();

            ApplyTranslations(products);
            return products;
        }

        public async Task<List<Category>> GetCategoriesAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .Include(c => c.Translations.Where(t => t.LanguageId == languageId))
                .Include(c => c.Products.Where(p => p.IsActive))
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            foreach (var category in categories)
            {
                var translation = category.Translations.FirstOrDefault();
                if (translation != null)
                {
                    category.Name = translation.Name;
                    category.Description = translation.Description;
                }
            }

            return categories;
        }

        public async Task<Category?> GetCategoryByIdAsync(int id, string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var category = await _context.Categories
                .Include(c => c.Translations.Where(t => t.LanguageId == languageId))
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);

            if (category != null)
            {
                var translation = category.Translations.FirstOrDefault();
                if (translation != null)
                {
                    category.Name = translation.Name;
                    category.Description = translation.Description;
                }
            }

            return category;
        }

        public async Task<List<Brand>> GetActiveBrandsAsync()
        {
            return await _context.Brands
                .Where(b => b.IsActive)
                .OrderBy(b => b.DisplayOrder)
                .ToListAsync();
        }

        public async Task IncrementViewCountAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product != null)
            {
                product.ViewCount++;
                await _context.SaveChangesAsync();
            }
        }

        private void ApplyTranslations(List<Product> products)
        {
            foreach (var product in products)
            {
                ApplyTranslation(product);
            }
        }

        private void ApplyTranslation(Product product)
        {
            var translation = product.Translations.FirstOrDefault();
            if (translation != null)
            {
                product.Name = translation.Name;
                product.ShortDescription = translation.ShortDescription;
                product.FullDescription = translation.FullDescription;
                product.MetaTitle = translation.MetaTitle;
                product.MetaDescription = translation.MetaDescription;
            }
        }
    }
}
