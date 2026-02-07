using System.Diagnostics;
using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using KurumsalWebsite.Models.ViewModels;
using KurumsalWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly ILanguageService _languageService;
        private readonly IContentService _contentService;
        private readonly IProductService _productService;

        public HomeController(
            ILogger<HomeController> logger, 
            ApplicationDbContext context,
            ILanguageService languageService,
            IContentService contentService,
            IProductService productService)
        {
            _logger = logger;
            _context = context;
            _languageService = languageService;
            _contentService = contentService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var langCode = _languageService.GetCurrentLanguageCode();

            var viewModel = new ShopHomeViewModel
            {
                Sliders = await _contentService.GetSlidersAsync(langCode),
                Categories = await _productService.GetCategoriesAsync(langCode),
                Brands = await _productService.GetActiveBrandsAsync(),
                FeaturedProducts = await _productService.GetFeaturedProductsAsync(langCode, 8),
                NewArrivals = await _productService.GetNewArrivalsAsync(langCode, 8),
                BestSellers = await _productService.GetBestSellersAsync(langCode, 8),
                SiteSettings = await _contentService.GetSiteSettingsAsync(langCode)
            };

            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = langCode;

            return View(viewModel);
        }

        public async Task<IActionResult> About()
        {
            var langCode = _languageService.GetCurrentLanguageCode();
            var aboutUs = await _contentService.GetAboutUsAsync(langCode);
            var teamMembers = await _contentService.GetTeamMembersAsync(langCode);
            
            ViewBag.TeamMembers = teamMembers;
            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = langCode;
            
            return View(aboutUs);
        }

        public async Task<IActionResult> Contact()
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync();
            
            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = _languageService.GetCurrentLanguageCode();
            
            return View(contact);
        }

        [HttpGet]
        public IActionResult SetLanguage(string lang, string returnUrl)
        {
            _languageService.SetCurrentLanguage(lang);
            
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(ContactMessage message)
        {
            if (ModelState.IsValid)
            {
                message.CreatedAt = DateTime.UtcNow;
                _context.ContactMessages.Add(message);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Mesajiniz basariyla gonderildi. En kisa surede size donus yapacagiz.";
                return RedirectToAction(nameof(Contact));
            }
            
            var contact = await _context.Contacts.FirstOrDefaultAsync();
            return View("Contact", contact);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
