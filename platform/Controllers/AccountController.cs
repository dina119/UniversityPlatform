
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
using LMS.Data;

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
    return View(new LoginViewModel());
}

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
{
    ViewData["ReturnUrl"] = returnUrl;

    // 1. تنظيف الـ ModelState بناءً على نوع المستخدم عشان الفورم متترفضش
    if (model.Role == UserRole.Student)
    {
        ModelState.Remove("Email");
    }
    else if (model.Role == UserRole.Teacher || model.Role == UserRole.Admin)
    {
        ModelState.Remove("StudentCode");
    }

    if (!ModelState.IsValid)
        return View(model);

    ApplicationUser? user = null;

    // 2. البحث عن المستخدم في الجدول الواحد
    if (model.Role == UserRole.Student)
    {
        if (string.IsNullOrEmpty(model.StudentCode))
        {
            ModelState.AddModelError("", "ادخل رقم القيد");
            return View(model);
        }

        // طالب: نبحث بالكود ونتأكد إن الـ Role بتاعه طالب فعلاً
        user = _userManager.Users.FirstOrDefault(u => u.StudentCode == model.StudentCode && u.Role == model.Role);
    }
    else if (model.Role == UserRole.Teacher || model.Role == UserRole.Admin)
    {
        if (string.IsNullOrEmpty(model.Email))
        {
            ModelState.AddModelError("", "ادخل البريد الإلكتروني");
            return View(model);
        }

        // معلم أو مشرف: نبحث بالإيميل ونتأكد إن الـ Role بتاعه مطابق للاختيار
        user = _userManager.Users.FirstOrDefault(u => u.Email == model.Email && u.Role == model.Role);
    }

    // 3. لو المستخدم مش موجود أو اختار Role غير اللي متسجل بيه
    if (user == null)
    {
        ModelState.AddModelError("", "بيانات تسجيل الدخول غير صحيحة");
        return View(model);
    }

    // 4. التحقق من كلمة المرور
    var isValid = await _userManager.CheckPasswordAsync(user, model.Password);

    if (!isValid)
    {
        ModelState.AddModelError("", "بيانات تسجيل الدخول غير صحيحة");
        return View(model);
    }

    // ✅ تسجيل الدخول
    await _signInManager.SignInAsync(user, model.RememberMe);

    // 🔁 التوجيه
    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        return Redirect(returnUrl);

    return RedirectByRole(user.Role);
}       // ──────────────────────────────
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