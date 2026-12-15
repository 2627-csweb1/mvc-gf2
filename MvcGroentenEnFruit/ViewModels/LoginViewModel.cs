using System.ComponentModel.DataAnnotations;

namespace MvcGroentenEnFruit.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string UserName { get; set; } = string.Empty;
        
        [DataType(DataType.Password)]
        [Required]
        [Range(0,9999)]
        public string Password { get; set; } = string.Empty;
    }
}
