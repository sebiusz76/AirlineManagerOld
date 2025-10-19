using AirlineManager.Data;
using AirlineManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineManager.Services
{
    public class LanguageService : ILanguageService
    {
        private readonly ApplicationDbContext _context;

        public LanguageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Language>> GetAllAsync()
        {
            return await _context.Languages.OrderBy(l => l.Name).ToListAsync();
        }

        public async Task<string> GetCurrentLanguageCodeAsync(HttpContext context)
        {
            var cookie = context.Request.Cookies["AppLanguage"];
            var exists = await _context.Languages.AnyAsync(l => l.Code == cookie);
            return exists ? cookie : (await _context.Languages.FirstAsync(l => l.IsDefault)).Code;
        }

    }
}
