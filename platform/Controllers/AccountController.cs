using LMS.Data;
using LMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using platform.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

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
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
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

    var user = _userManager.Users
        .FirstOrDefault(u => u.StudentCode == model.StudentCode);

    if (user == null)
    {
        ModelState.AddModelError("", "كود الطالب أو كلمة المرور غير صحيحة");
        return View(model);
    }

  

    var isValid = await _userManager.CheckPasswordAsync(user, model.Password);

    if (!isValid)
    {
        ModelState.AddModelError("", "كود الطالب أو كلمة المرور غير صحيحة");
        return View(model);
    }

    await _signInManager.SignInAsync(user, model.RememberMe);

    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        return Redirect(returnUrl);

    return RedirectByRole(user.Role);
}

        // ──────────────────────────────
        // POST: /Account/Logout
        // ──────────────────────────────
        [HttpPost] // يفضل دائماً أن يكون Logout من نوع POST لأسباب أمنية
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        // ──────────────────────────────
        // Helpers
        // ──────────────────────────────
        private IActionResult RedirectByRole(UserRole role) => role switch
        {
            UserRole.Student => RedirectToAction("Index",     "Student"),
            UserRole.Teacher => RedirectToAction("Index",     "Teacher"),
            UserRole.Admin   => RedirectToAction("Dashboard", "Admin"),
            _                => RedirectToAction("Index",     "Home")
        };

        private async Task EnsureRoleExistsAsync(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));
        }

        private List<SelectListItem> GetDepartmentSelectList() =>
            _context.Departments
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text  = d.Name
                })
                .ToList();
    }
}