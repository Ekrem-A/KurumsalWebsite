using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync();
            if (settings == null)
            {
                settings = new SiteSettings { SiteName = "Kurumsal Website" };
                _context.SiteSettings.Add(settings);
                await _context.SaveChangesAsync();
            }
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SiteSettings settings)
        {
            if (ModelState.IsValid)
            {
                settings.UpdatedAt = DateTime.UtcNow;
                _context.Update(settings);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Site ayarlarý baþarýyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(settings);
        }

        public async Task<IActionResult> About()
        {
            var about = await _context.AboutUs.FirstOrDefaultAsync();
            if (about == null)
            {
                about = new AboutUs { Title = "Hakkýmýzda", Content = "" };
                _context.AboutUs.Add(about);
                await _context.SaveChangesAsync();
            }
            return View(about);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> About(AboutUs about)
        {
            if (ModelState.IsValid)
            {
                about.UpdatedAt = DateTime.UtcNow;
                _context.Update(about);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hakkýmýzda bilgileri baþarýyla güncellendi.";
                return RedirectToAction(nameof(About));
            }
            return View(about);
        }

        public async Task<IActionResult> Contact()
        {
            var contact = await _context.Contacts.FirstOrDefaultAsync();
            if (contact == null)
            {
                contact = new Contact { Address = "", Phone = "" };
                _context.Contacts.Add(contact);
                await _context.SaveChangesAsync();
            }
            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(Contact contact)
        {
            if (ModelState.IsValid)
            {
                contact.UpdatedAt = DateTime.UtcNow;
                _context.Update(contact);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ýletiþim bilgileri baþarýyla güncellendi.";
                return RedirectToAction(nameof(Contact));
            }
            return View(contact);
        }
    }
}
