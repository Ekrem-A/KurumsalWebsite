using KurumsalWebsite.Models.ViewModels;
using KurumsalWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KurumsalWebsite.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly ILanguageService _languageService;
        private const string CartSessionKey = "CartSessionId";

        public CartController(ICartService cartService, ILanguageService languageService)
        {
            _cartService = cartService;
            _languageService = languageService;
        }

        private string GetSessionId()
        {
            if (HttpContext.Session.GetString(CartSessionKey) == null)
            {
                HttpContext.Session.SetString(CartSessionKey, Guid.NewGuid().ToString());
            }
            return HttpContext.Session.GetString(CartSessionKey)!;
        }

        private string? GetUserId()
        {
            return User.Identity?.IsAuthenticated == true 
                ? User.FindFirstValue(ClaimTypes.NameIdentifier) 
                : null;
        }

        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync(GetUserId(), GetSessionId());

            var viewModel = new CartViewModel
            {
                Cart = cart,
                FreeShippingThreshold = 1000m
            };

            if (cart != null && cart.Items.Any())
            {
                viewModel.Items = cart.Items.Select(i => new CartItemViewModel
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "",
                    ProductImageUrl = i.Product?.MainImageUrl,
                    ProductSlug = i.Product?.Slug,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    TotalPrice = i.TotalPrice,
                    IsInStock = i.Product?.IsInStock ?? false,
                    StockQuantity = i.Product?.StockQuantity ?? 0
                }).ToList();

                viewModel.SubTotal = cart.TotalAmount;
                viewModel.FreeShipping = viewModel.SubTotal >= viewModel.FreeShippingThreshold;
                viewModel.ShippingCost = viewModel.FreeShipping ? 0 : 49.99m;
                viewModel.TotalAmount = viewModel.SubTotal + viewModel.ShippingCost;
            }

            ViewBag.Languages = await _languageService.GetActiveLanguagesAsync();
            ViewBag.CurrentLanguage = _languageService.GetCurrentLanguageCode();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var item = await _cartService.AddToCartAsync(GetUserId(), GetSessionId(), productId, quantity);

            if (item == null)
            {
                return Json(new { success = false, message = "Urun sepete eklenemedi." });
            }

            var cartCount = await _cartService.GetCartItemCountAsync(GetUserId(), GetSessionId());

            return Json(new { 
                success = true, 
                message = "Urun sepete eklendi.",
                cartCount = cartCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int itemId, int quantity)
        {
            var result = await _cartService.UpdateQuantityAsync(itemId, quantity);

            if (!result)
            {
                return Json(new { success = false, message = "Islem basarisiz." });
            }

            var cart = await _cartService.GetCartAsync(GetUserId(), GetSessionId());
            var item = cart?.Items.FirstOrDefault(i => i.Id == itemId);

            return Json(new { 
                success = true,
                itemTotal = item?.TotalPrice ?? 0,
                cartTotal = cart?.TotalAmount ?? 0,
                cartCount = cart?.TotalItems ?? 0
            });
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int itemId)
        {
            var result = await _cartService.RemoveFromCartAsync(itemId);

            if (!result)
            {
                return Json(new { success = false, message = "Urun silinemedi." });
            }

            var cartCount = await _cartService.GetCartItemCountAsync(GetUserId(), GetSessionId());
            var cart = await _cartService.GetCartAsync(GetUserId(), GetSessionId());

            return Json(new { 
                success = true,
                cartTotal = cart?.TotalAmount ?? 0,
                cartCount = cartCount
            });
        }

        [HttpPost]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync(GetUserId(), GetSessionId());
            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var count = await _cartService.GetCartItemCountAsync(GetUserId(), GetSessionId());
            return Json(new { count });
        }

        [HttpGet]
        public async Task<IActionResult> MiniCart()
        {
            var cart = await _cartService.GetCartAsync(GetUserId(), GetSessionId());
            return PartialView("_MiniCart", cart);
        }
    }
}
