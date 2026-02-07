using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Services
{
    public interface ILanguageService
    {
        Task<List<Language>> GetActiveLanguagesAsync();
        Task<Language?> GetLanguageByCodeAsync(string code);
        Task<Language?> GetDefaultLanguageAsync();
        Task<int> GetLanguageIdAsync(string code);
        string GetCurrentLanguageCode();
        void SetCurrentLanguage(string code);
    }

    public class LanguageService : ILanguageService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string LanguageCookieName = "CurrentLanguage";

        public LanguageService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<Language>> GetActiveLanguagesAsync()
        {
            return await _context.Languages
                .Where(l => l.IsActive)
                .OrderBy(l => l.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Language?> GetLanguageByCodeAsync(string code)
        {
            return await _context.Languages
                .FirstOrDefaultAsync(l => l.Code == code && l.IsActive);
        }

        public async Task<Language?> GetDefaultLanguageAsync()
        {
            return await _context.Languages
                .FirstOrDefaultAsync(l => l.IsDefault && l.IsActive);
        }

        public async Task<int> GetLanguageIdAsync(string code)
        {
            var language = await GetLanguageByCodeAsync(code);
            if (language != null)
                return language.Id;

            var defaultLanguage = await GetDefaultLanguageAsync();
            return defaultLanguage?.Id ?? 1;
        }

        public string GetCurrentLanguageCode()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
                return "tr";

            // Check cookie
            if (httpContext.Request.Cookies.TryGetValue(LanguageCookieName, out var cookieValue))
            {
                return cookieValue;
            }

            // Check query string
            if (httpContext.Request.Query.TryGetValue("lang", out var queryValue))
            {
                return queryValue.ToString();
            }

            // Check Accept-Language header
            var acceptLanguage = httpContext.Request.Headers["Accept-Language"].ToString();
            if (!string.IsNullOrEmpty(acceptLanguage))
            {
                var preferredLanguage = acceptLanguage.Split(',').FirstOrDefault()?.Split('-').FirstOrDefault();
                if (!string.IsNullOrEmpty(preferredLanguage))
                {
                    return preferredLanguage;
                }
            }

            return "tr"; // Default language
        }

        public void SetCurrentLanguage(string code)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext != null)
            {
                httpContext.Response.Cookies.Append(LanguageCookieName, code, new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax
                });
            }
        }
    }
}
