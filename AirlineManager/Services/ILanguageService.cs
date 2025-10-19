using AirlineManager.Models;

namespace AirlineManager.Services
{
    public interface ILanguageService
    {
        Task<List<Language>> GetAllAsync();
        Task<string> GetCurrentLanguageCodeAsync(HttpContext context);

    }
}
