using System.ComponentModel.DataAnnotations;

namespace MvcGroentenEnFruit.ViewModels
{
    public class RegisterViewModel : LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        [Range(0,9999)]
        [Compare(nameof(Password), ErrorMessage ="Passwords do not match!")]
        public string ConfirmPassword { get; set; }=string.Empty;
    }
}
