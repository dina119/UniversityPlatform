using LMS.Data;
using LMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using platform.Models;

namespace LMS.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ──────────────────────────────
        // GET: /Account/Register
        // ──────────────────────────────
        [HttpGet]
    public IActionResult Register()
    {
     var model = new RegisterViewModel
    {
        Departments = _context.Departments
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList()
    };

    return View(model);
    }

        // ──────────────────────────────
        // POST: /Account/Register
        // ──────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) 
                { 
                 model.Departments = _context.Departments
             .Select(d => new SelectListItem
             {
                 Value = d.Id.ToString(),
                Text = d.Name
             }).ToList();
                return View(model);
                }
           
            var user = new ApplicationUser
            {
                UserName      = model.Email,
                Email         = model.Email,
                FullName      = model.FullName,
                Role          = model.Role,
               DepartmentId = model.DepartmentId,
                PhoneNumber = model.PhoneNumber

            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            // Ensure the role exists in the database, then assign it
            var roleName = model.Role.ToString();
            await EnsureRoleExistsAsync(roleName);
            await _userManager.AddToRoleAsync(user, roleName);

            // Sign in and redirect based on role
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectByRole(model.Role);
        }

        // ──────────────────────────────
        // GET: /Account/Login
        // ──────────────────────────────
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // ──────────────────────────────
        // POST: /Account/Login
        // ──────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة");
                return View(model);
            }

            // Resolve user role and redirect
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return RedirectToAction("Login");

            // Honour returnUrl only for local URLs
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectByRole(user.Role);
        }

        // ──────────────────────────────
        // POST: /Account/Logout
        // ──────────────────────────────
     
        
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // ──────────────────────────────
        // Helpers
        // ──────────────────────────────
        private IActionResult RedirectByRole(UserRole role) => role switch
        {
            UserRole.Student => RedirectToAction("Index", "Student"),
            UserRole.Teacher => RedirectToAction("Index", "Teacher"),
            UserRole.Admin   => RedirectToAction("Dashboard", "Admin"),
            _                => RedirectToAction("Index",     "Home")
        };

        private async Task EnsureRoleExistsAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}
