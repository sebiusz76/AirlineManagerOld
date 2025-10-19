using AirlineManager.Data;
using AirlineManager.Models;

namespace AirlineManager.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly ApplicationDbContext _context;
        private Language _currentLanguage;

        public TranslationService(ApplicationDbContext context)
        {
            _currentLanguage = context.Languages.FirstOrDefault(l => l.IsDefault) ?? new Language { Code = "en" };
            _context = context;
        }

        public void SetLanguage(string code)
        {
            var lang = _context.Languages.FirstOrDefault(l => l.Code == code);
            if (lang != null) _currentLanguage = lang;
        }

        public string Translate(string key)
        {
            var translation = _context.Translations
                .FirstOrDefault(t => t.Key == key && t.LanguageId == _currentLanguage.Id);
            return translation?.Value ?? $"[{key}]";
        }

    }
}
