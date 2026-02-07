using KurumsalWebsite.Data;
using KurumsalWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KurumsalWebsite.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LanguagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LanguagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var languages = await _context.Languages.OrderBy(l => l.DisplayOrder).ToListAsync();
            return View(languages);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Language language)
        {
            if (ModelState.IsValid)
            {
                // Check if code already exists
                if (await _context.Languages.AnyAsync(l => l.Code == language.Code))
                {
                    ModelState.AddModelError("Code", "Bu dil kodu zaten mevcut.");
                    return View(language);
                }

                _context.Languages.Add(language);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Dil basariyla eklendi.";
                return RedirectToAction(nameof(Index));
            }
            return View(language);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var language = await _context.Languages.FindAsync(id);
            if (language == null)
            {
                return NotFound();
            }
            return View(language);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Language language)
        {
            if (id != language.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // If setting as default, unset other defaults
                    if (language.IsDefault)
                    {
                        var otherDefaults = await _context.Languages
                            .Where(l => l.IsDefault && l.Id != language.Id)
                            .ToListAsync();
                        foreach (var l in otherDefaults)
                        {
                            l.IsDefault = false;
                        }
                    }

                    _context.Update(language);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Dil basariyla guncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Languages.AnyAsync(e => e.Id == language.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(language);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var language = await _context.Languages.FindAsync(id);
            if (language != null)
            {
                if (language.IsDefault)
                {
                    TempData["Error"] = "Varsayilan dil silinemez.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Languages.Remove(language);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Dil basariyla silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id)
        {
            var language = await _context.Languages.FindAsync(id);
            if (language != null)
            {
                // Unset all defaults
                var allLanguages = await _context.Languages.ToListAsync();
                foreach (var l in allLanguages)
                {
                    l.IsDefault = l.Id == id;
                }
                await _context.SaveChangesAsync();
                TempData["Success"] = "Varsayilan dil guncellendi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
