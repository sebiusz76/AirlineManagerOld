using AirlineManager.Data;
using AirlineManager.Models;
using static System.Net.WebRequestMethods;

namespace AirlineManager.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly ApplicationDbContext _context;
        private Language _currentLanguage;
        private readonly IHttpContextAccessor _http;

        public TranslationService(ApplicationDbContext context, IHttpContextAccessor http)
        {
            _currentLanguage = context.Languages.FirstOrDefault(l => l.IsDefault) ?? new Language { Code = "en" };
            _context = context;
            _http = http;
        }

        public void SetLanguage(string code)
        {
            var lang = _context.Languages.FirstOrDefault(l => l.Code == code);
            if (lang != null) _currentLanguage = lang;
        }

        public string Translate(string key)
        {
            var langCode = _http.HttpContext?.Request?.Cookies["AppLanguage"] ?? "pl";
            var language = _context.Languages.FirstOrDefault(l => l.Code == langCode)
                           ?? _context.Languages.FirstOrDefault(l => l.IsDefault);

            var translation = _context.Translations
                .FirstOrDefault(t => t.Key == key && t.LanguageId == language.Id);

            return translation?.Value ?? $"[{key}]";

        }

    }
}
