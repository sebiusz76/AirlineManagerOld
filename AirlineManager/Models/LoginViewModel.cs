using AirlineManager.Services;
using System.ComponentModel.DataAnnotations;

namespace AirlineManager.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var T = (ITranslationService)validationContext.GetService(typeof(ITranslationService));
            var results = new List<ValidationResult>();

            if (string.IsNullOrWhiteSpace(Email))
                results.Add(new ValidationResult(T.Translate("Email_Required"), new[] { nameof(Email) }));

            if (string.IsNullOrWhiteSpace(Password))
                results.Add(new ValidationResult(T.Translate("Password_Required"), new[] { nameof(Password) }));

            return results;
        }


    }
}
