using AirlineManager.Services;
using System.ComponentModel.DataAnnotations;

namespace AirlineManager.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email_Required")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password_Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }        
    }
}
