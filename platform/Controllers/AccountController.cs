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
        // GET: /Account/Register
        // ──────────────────────────────
        [HttpGet]
        public IActionResult Register()
        {
            var model = new RegisterViewModel
            {
                Departments = GetDepartmentSelectList()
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
            // Prevent Admin self-registration via UI
            if (model.Role == UserRole.Admin)
            {
                ModelState.AddModelError(string.Empty, "لا يمكن إنشاء حساب مشرف من هنا.");
                model.Departments = GetDepartmentSelectList();
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                model.Departments = GetDepartmentSelectList();
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName     = model.Email,
                Email        = model.Email,
                FullName     = model.FullName,
                Role         = model.Role,
                DepartmentId = model.DepartmentId,
                PhoneNumber  = model.PhoneNumber,
                CreatedAt    = DateTime.Now, // 🔴 إضافة وقت التسجيل لترتيب طلبات المعلمين عند الأدمن
                // Students are auto-approved; Teachers require Admin approval
                IsApproved   = (model.Role == UserRole.Student)
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                model.Departments = GetDepartmentSelectList();
                return View(model);
            }

            // Ensure Role exists and assign it
            var roleName = model.Role.ToString();
            await EnsureRoleExistsAsync(roleName);
            await _userManager.AddToRoleAsync(user, roleName);

            // Teachers must wait for approval — do NOT sign them in
            if (model.Role == UserRole.Teacher)
            {
                // توجيه المدرس لصفحة الانتظار
                return RedirectToAction(nameof(PendingApproval));
            }

            // Students are approved immediately, so sign them in
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectByRole(model.Role);
        }

        // ──────────────────────────────
        // GET: /Account/PendingApproval
        // ──────────────────────────────
        [HttpGet]
        public IActionResult PendingApproval()
        {
            return View();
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

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            // Block unapproved users before attempting sign-in (خاص بالمعلمين قيد الانتظار)
            if (!user.IsApproved)
            {
                ModelState.AddModelError(string.Empty, "حسابك قيد المراجعة من الإدارة. سيتم إشعارك عند الموافقة.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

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