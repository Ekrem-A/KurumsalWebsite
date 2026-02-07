using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Services
{
    public interface IContentService
    {
        Task<List<Service>> GetServicesAsync(string languageCode);
        Task<AboutUs?> GetAboutUsAsync(string languageCode);
        Task<List<Slider>> GetSlidersAsync(string languageCode);
        Task<List<TeamMember>> GetTeamMembersAsync(string languageCode);
        Task<SiteSettings?> GetSiteSettingsAsync(string languageCode);
    }

    public class ContentService : IContentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILanguageService _languageService;

        public ContentService(ApplicationDbContext context, ILanguageService languageService)
        {
            _context = context;
            _languageService = languageService;
        }

        public async Task<List<Service>> GetServicesAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var services = await _context.Services
                .Where(s => s.IsActive)
                .Include(s => s.Translations.Where(t => t.LanguageId == languageId))
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            // Apply translations
            foreach (var service in services)
            {
                var translation = service.Translations.FirstOrDefault();
                if (translation != null)
                {
                    service.Title = translation.Title;
                    service.Description = translation.Description;
                }
            }

            return services;
        }

        public async Task<AboutUs?> GetAboutUsAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var aboutUs = await _context.AboutUs
                .Include(a => a.Translations.Where(t => t.LanguageId == languageId))
                .FirstOrDefaultAsync();

            if (aboutUs != null)
            {
                var translation = aboutUs.Translations.FirstOrDefault();
                if (translation != null)
                {
                    aboutUs.Title = translation.Title;
                    aboutUs.Content = translation.Content;
                    aboutUs.Mission = translation.Mission;
                    aboutUs.Vision = translation.Vision;
                }
            }

            return aboutUs;
        }

        public async Task<List<Slider>> GetSlidersAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var sliders = await _context.Sliders
                .Where(s => s.IsActive)
                .Include(s => s.Translations.Where(t => t.LanguageId == languageId))
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();

            // Apply translations
            foreach (var slider in sliders)
            {
                var translation = slider.Translations.FirstOrDefault();
                if (translation != null)
                {
                    slider.Title = translation.Title;
                    slider.Description = translation.Description;
                    slider.ButtonText = translation.ButtonText;
                }
            }

            return sliders;
        }

        public async Task<List<TeamMember>> GetTeamMembersAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var members = await _context.TeamMembers
                .Where(t => t.IsActive)
                .Include(t => t.Translations.Where(tr => tr.LanguageId == languageId))
                .OrderBy(t => t.DisplayOrder)
                .ToListAsync();

            // Apply translations
            foreach (var member in members)
            {
                var translation = member.Translations.FirstOrDefault();
                if (translation != null)
                {
                    member.Position = translation.Position;
                    member.Bio = translation.Bio;
                }
            }

            return members;
        }

        public async Task<SiteSettings?> GetSiteSettingsAsync(string languageCode)
        {
            var languageId = await _languageService.GetLanguageIdAsync(languageCode);

            var settings = await _context.SiteSettings
                .Include(s => s.Translations.Where(t => t.LanguageId == languageId))
                .FirstOrDefaultAsync();

            if (settings != null)
            {
                var translation = settings.Translations.FirstOrDefault();
                if (translation != null)
                {
                    settings.SiteName = translation.SiteName;
                    settings.MetaDescription = translation.MetaDescription;
                    settings.MetaKeywords = translation.MetaKeywords;
                    settings.FooterText = translation.FooterText;
                }
            }

            return settings;
        }
    }
}
