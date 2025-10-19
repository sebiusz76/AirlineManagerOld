using AirlineManager.Data;
using AirlineManager.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirlineManager.Controllers
{
    public class LocalizationController : Controller
    {
        //private readonly ITranslationService _translationService;
        private readonly ApplicationDbContext _context;


        //public LocalizationController(ITranslationService translationService)
        //{
        //    _translationService = translationService;
        //}

        public LocalizationController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> SetLanguage(string langCode)
        {
            // Save languages in cookies (for current user)
            Response.Cookies.Append(
                "AppLanguage",
                langCode,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    HttpOnly = false
                });
            
            // Set new default language in database
            var currentDefault = await _context.Languages.FirstOrDefaultAsync(l => l.IsDefault);
            if (currentDefault != null && currentDefault.Code != langCode)
                currentDefault.IsDefault = false;

            var newLang = await _context.Languages.FirstOrDefaultAsync(l => l.Code == langCode);
            if (newLang != null)
                newLang.IsDefault = true;

            await _context.SaveChangesAsync();

            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
