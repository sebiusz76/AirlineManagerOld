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
                // Example Translations
                //new Translation { Key = "", Value = "", LanguageId = enLang.Id },
                //new Translation { Key = "", Value = "", LanguageId = plLang.Id },

                // FrontEnd Menu Translations
                new Translation { Key = "Home_Menu", Value = "Home", LanguageId = enLang.Id },
                new Translation { Key = "Home_Menu", Value = "Start", LanguageId = plLang.Id },

                new Translation { Key = "Privacy_Menu", Value = "Privacy", LanguageId = enLang.Id },
                new Translation { Key = "Privacy_Menu", Value = "Polityka prywatności", LanguageId = plLang.Id },

                new Translation { Key = "SignIn_Menu", Value = "Sign In", LanguageId = enLang.Id },
                new Translation { Key = "SignIn_Menu", Value = "Logowanie", LanguageId = plLang.Id },

                new Translation { Key = "Register_Menu", Value = "Register", LanguageId = enLang.Id },
                new Translation { Key = "Register_Menu", Value = "Rejestracja", LanguageId = plLang.Id },

                // Home Translations
                

                    
                // Sign-In and Register Forms Translations
                new Translation { Key = "SignIn_Title", Value = "Sign In", LanguageId = enLang.Id },
                new Translation { Key = "SignIn_Title", Value = "Logowanie", LanguageId = plLang.Id },

                new Translation { Key = "Register_Title", Value = "Register", LanguageId = enLang.Id },
                new Translation { Key = "Register_Title", Value = "Rejestracja", LanguageId = plLang.Id },

                new Translation { Key = "Email", Value = "Email address", LanguageId = enLang.Id },
                new Translation { Key = "Email", Value = "Adres email", LanguageId = plLang.Id },
                
                new Translation { Key = "Password", Value = "Password", LanguageId = enLang.Id },
                new Translation { Key = "Password", Value = "Hasło", LanguageId = plLang.Id },

                new Translation { Key = "Confirm_Password", Value = "Confirm Password", LanguageId = enLang.Id },
                new Translation { Key = "Confirm_Password", Value = "Potwierdź hasło", LanguageId = plLang.Id },

                new Translation { Key = "Login_Button", Value = "Log In", LanguageId = enLang.Id },
                new Translation { Key = "Login_Button", Value = "Zaloguj", LanguageId = plLang.Id },

                new Translation { Key = "Register_Button", Value = "Register", LanguageId = enLang.Id },
                new Translation { Key = "Register_Button", Value = "Zarejestruj", LanguageId = plLang.Id },

                new Translation { Key = "Remember_Me", Value = "Remember me", LanguageId = enLang.Id },
                new Translation { Key = "Remember_Me", Value = "Zapamiętaj mnie", LanguageId = plLang.Id },

                new Translation { Key = "Email_Required", Value = "Email is required", LanguageId = enLang.Id },
                new Translation { Key = "Email_Required", Value = "Adres email jest wymagany", LanguageId = plLang.Id },

                new Translation { Key = "Password_Required", Value = "Password is required", LanguageId = enLang.Id },
                new Translation { Key = "Password_Required", Value = "Hasło jest wymagane", LanguageId = plLang.Id },

                new Translation { Key = "Confirm_Password_Required", Value = "Confirm password is required", LanguageId = enLang.Id },
                new Translation { Key = "Confirm_Password_Required", Value = "Potwierdzenie hasła jest wymagane", LanguageId = plLang.Id },

                new Translation { Key = "Compare_Password", Value = "Password must match", LanguageId = enLang.Id },
                new Translation { Key = "Compare_Password", Value = "Hasła muszą być identyczne", LanguageId = plLang.Id },

                // Dashboard Translations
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
