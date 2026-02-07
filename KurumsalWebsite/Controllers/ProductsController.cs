using KurumsalWebsite.Models;
using KurumsalWebsite.Models.ViewModels;
using KurumsalWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace KurumsalWebsite.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ILanguageService _languageService;

        public ProductsController(IProductService productService, ILanguageService languageService)
        {
            _productService = productService;
            _languageService = languageService;
        }

        public async Task<IActionResult> Index(int? category, int? brand, string? search, string? sort, int page = 1)
        {
            var langCode = _languageService.GetCurrentLanguageCode();
            const int pageSize = 12;

            var viewModel = new ProductListViewModel
            {
                CategoryId = category,
                BrandId = brand,
                Search = search,
                SortBy = sort,
                CurrentPage = page,
                PageSize = pageSize,
                Products = await _productService.GetProductsAsync(langCode, category, brand, search, sort, page, pageSize),
                TotalProducts = await _productService.GetProductCountAsync(category, brand, search),
                Categories = await _productService.GetCategoriesAsync(langCode),
                Brands = await _productService.GetActiveBrandsAsync()
            };

            if (category.HasValue)
            {
                viewModel.CurrentCategory = await _productService.GetCategoryByIdAsync(category.Value, langCode);
            }

            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = langCode;

            return View(viewModel);
        }

        public async Task<IActionResult> Detail(string slug)
        {
            if (string.IsNullOrEmpty(slug))
                return NotFound();

            var langCode = _languageService.GetCurrentLanguageCode();
            var product = await _productService.GetProductBySlugAsync(slug, langCode);

            if (product == null)
                return NotFound();

            // Increment view count
            await _productService.IncrementViewCountAsync(product.Id);

            var viewModel = new ProductDetailViewModel
            {
                Product = product,
                RelatedProducts = await _productService.GetRelatedProductsAsync(product.Id, langCode),
                Category = product.Category
            };

            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = langCode;

            return View(viewModel);
        }

        public async Task<IActionResult> Category(int id)
        {
            return RedirectToAction(nameof(Index), new { category = id });
        }

        public async Task<IActionResult> Brand(int id)
        {
            return RedirectToAction(nameof(Index), new { brand = id });
        }

        public async Task<IActionResult> Search(string q)
        {
            return RedirectToAction(nameof(Index), new { search = q });
        }
    }
}
