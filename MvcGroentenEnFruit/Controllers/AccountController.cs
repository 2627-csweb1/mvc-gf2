using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MvcGroentenEnFruit.ViewModels;

namespace MvcGroentenEnFruit.Controllers
{
    public class AccountController : Controller
    {
        UserManager<IdentityUser> _userManager;
        SignInManager<IdentityUser> _signInManager;
        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        #region Login
        public IActionResult Login()
        { return View(); }
        [HttpPost]
        public async Task<IActionResult> LoginAsync(LoginViewModel login)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(login.UserName);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, login.Password, false, false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                ModelState.AddModelError("", "Problemen met inloggen!");
            }
            return View();
        }
        #endregion
        #region Register
        public IActionResult Register()
        { return View(); }
        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegisterViewModel register)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = register.UserName,
                    Email = register.Email
                };
                var result = await _userManager.CreateAsync(user, register.Password);
                if (result.Succeeded)
                {
                    return View("login");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View();
        }
        #endregion
        public async Task<IActionResult> LogoutAsync()
        { 
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login"); 
        }
        public IActionResult AdminOverview()
        {
            var model = new AdminViewModel();
            model.Users = _userManager.Users;
            return View(model);
        }
    }
}