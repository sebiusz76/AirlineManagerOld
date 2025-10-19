using AirlineManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirlineManager.Components
{
    public class LanguageSelectorViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public LanguageSelectorViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var languages = await _context.Languages.OrderBy(l => l.Name).ToListAsync();

            var currentLang = HttpContext.Request.Cookies["AppLanguage"];
            if (string.IsNullOrEmpty(currentLang) || !languages.Any(l => l.Code == currentLang))
            {
                currentLang = languages.FirstOrDefault(l => l.IsDefault)?.Code ?? "en";
            }

            ViewBag.CurrentLanguage = currentLang;
            return View(languages);
        }

    }
}
