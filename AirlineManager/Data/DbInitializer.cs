using AirlineManager.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineManager.Data
{   
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync();

            // Add Defaut languages if not exist
            if (!context.Languages.Any())
            {
                var en = new Language { Code = "en", Name = "English", IsDefault = true };
                var pl = new Language { Code = "pl", Name = "Polski", IsDefault = false };

                context.Languages.AddRange(en, pl);
                await context.SaveChangesAsync();
            }

            // Add Default translations if not exist
            if (!context.Translations.Any())
            {
                var enLang = context.Languages.First(l => l.Code == "en");
                var plLang = context.Languages.First(l => l.Code == "pl");

                var translations = new List<Translation>
            {
                new Translation { Key = "Dashboard_Title", Value = "Admin Dashboard", LanguageId = enLang.Id },
                new Translation { Key = "Dashboard_Title", Value = "Panel administratora", LanguageId = plLang.Id },

                new Translation { Key = "Dashboard_Welcome", Value = "Welcome to AirlineManager", LanguageId = enLang.Id },
                new Translation { Key = "Dashboard_Welcome", Value = "Witaj w AirlineManager", LanguageId = plLang.Id }
            };

                context.Translations.AddRange(translations);
                await context.SaveChangesAsync();
            }
        }

    }
}
