using System.ComponentModel.DataAnnotations;

namespace AirlineManager.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email_Required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password_Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm_Password_Required")]        
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Compare_Password")]
        public string ConfirmPassword { get; set; }

    }
}
