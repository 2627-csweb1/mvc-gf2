using Microsoft.AspNetCore.Identity;
using System.ComponentModel;

namespace MvcGroentenEnFruit.ViewModels
{
    public class AdminViewModel
    {
        public IEnumerable<IdentityUser>? Users { get; set; }
    }
}
