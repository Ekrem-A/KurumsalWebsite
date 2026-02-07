using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Services
{
    public interface ICartService
    {
        Task<Cart> GetOrCreateCartAsync(string? userId, string sessionId);
        Task<Cart?> GetCartAsync(string? userId, string sessionId);
        Task<CartItem?> AddToCartAsync(string? userId, string sessionId, int productId, int quantity = 1);
        Task<bool> UpdateQuantityAsync(int cartItemId, int quantity);
        Task<bool> RemoveFromCartAsync(int cartItemId);
        Task ClearCartAsync(string? userId, string sessionId);
        Task MergeCartsAsync(string sessionId, string userId);
        Task<int> GetCartItemCountAsync(string? userId, string sessionId);
    }

    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Cart> GetOrCreateCartAsync(string? userId, string sessionId)
        {
            var cart = await GetCartAsync(userId, sessionId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    SessionId = string.IsNullOrEmpty(userId) ? sessionId : null,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<Cart?> GetCartAsync(string? userId, string sessionId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                return await _context.Carts
                    .Include(c => c.Items)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);
            }
            else
            {
                return await _context.Carts
                    .Include(c => c.Items)
                        .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.SessionId == sessionId);
            }
        }

        public async Task<CartItem?> AddToCartAsync(string? userId, string sessionId, int productId, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null || !product.IsActive)
                return null;

            var cart = await GetOrCreateCartAsync(userId, sessionId);

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = product.Price;
            }
            else
            {
                existingItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price,
                    AddedAt = DateTime.UtcNow
                };
                _context.CartItems.Add(existingItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return existingItem;
        }

        public async Task<bool> UpdateQuantityAsync(int cartItemId, int quantity)
        {
            var item = await _context.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.Id == cartItemId);

            if (item == null)
                return false;

            if (quantity <= 0)
            {
                _context.CartItems.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }

            if (item.Cart != null)
                item.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromCartAsync(int cartItemId)
        {
            var item = await _context.CartItems
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.Id == cartItemId);

            if (item == null)
                return false;

            _context.CartItems.Remove(item);

            if (item.Cart != null)
                item.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task ClearCartAsync(string? userId, string sessionId)
        {
            var cart = await GetCartAsync(userId, sessionId);
            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.Items);
                await _context.SaveChangesAsync();
            }
        }

        public async Task MergeCartsAsync(string sessionId, string userId)
        {
            var sessionCart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.SessionId == sessionId);

            if (sessionCart == null || !sessionCart.Items.Any())
                return;

            var userCart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (userCart == null)
            {
                // Transfer session cart to user
                sessionCart.UserId = userId;
                sessionCart.SessionId = null;
            }
            else
            {
                // Merge items
                foreach (var item in sessionCart.Items)
                {
                    var existingItem = userCart.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
                    if (existingItem != null)
                    {
                        existingItem.Quantity += item.Quantity;
                    }
                    else
                    {
                        userCart.Items.Add(new CartItem
                        {
                            ProductId = item.ProductId,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice
                        });
                    }
                }

                _context.Carts.Remove(sessionCart);
                userCart.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<int> GetCartItemCountAsync(string? userId, string sessionId)
        {
            var cart = await GetCartAsync(userId, sessionId);
            return cart?.TotalItems ?? 0;
        }
    }
}
