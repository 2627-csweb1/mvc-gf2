using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MvcGroentenEnFruit.ViewModels.Identity;

namespace MvcGroentenEnFruit.Controllers
{
    public class RolesController : Controller
    {
        RoleManager<IdentityRole> _roleManager;
        UserManager<IdentityUser> _userManager;
        public RolesController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public IActionResult Index()
        {
            return View(_roleManager.Roles);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(RoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (await _roleManager.RoleExistsAsync(model.RoleName))
                {
                    ModelState.AddModelError("", "Role exists!");
                }
                else
                {
                    var role = new IdentityRole(model.RoleName);
                    var result = await _roleManager.CreateAsync(role);
                    if (result.Succeeded)
                        return RedirectToAction("Index");
                    else
                    {
                        ModelState.AddModelError("", string.Join(',', result.Errors.Select(x => x.Description)));
                    }
                }
            }
            return View(model);
        }

        public IActionResult MapUserWithRole()
        {
            ViewBag.UserId = new SelectList(_userManager.Users, "Id", "Email");
            ViewBag.RoleId = new SelectList(_roleManager.Roles, "Id", "Name");
            return View();

        }
        [HttpPost]
        public async Task<IActionResult> MapUserWithRoleAsync(UserRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                var role = await _roleManager.FindByIdAsync(model.RoleId);
                if (user != null && role != null)
                {
                    var result = await _userManager.AddToRoleAsync(user, role.Name!);
                    if (result.Succeeded)
                        return RedirectToAction("Index");
                }
            }
            ViewBag.UserId = new SelectList(_userManager.Users, "Id", "Email");
            ViewBag.RoleId = new SelectList(_roleManager.Roles, "Id", "Name");
            return View(model);
        }
    }
}
