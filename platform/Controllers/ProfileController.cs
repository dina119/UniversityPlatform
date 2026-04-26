// 📁 Path: Controllers/ProfileController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using platform.Models;     // Replace with your actual namespace for ApplicationUser
using YourLMS.ViewModels;   // Replace with your actual namespace for ProfileViewModel

namespace YourLMS.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<ProfileController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        // ─── GET: /Profile ────────────────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                _logger.LogWarning("Profile accessed but user not found. Redirecting to login.");
                return RedirectToAction("Login", "Account");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "غير محدد";

            var viewModel = MapToViewModel(user, role);
            return View(viewModel);
        }

        // ─── POST: /Profile/ChangePassword ────────────────────────────────────

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Re-populate read-only fields regardless of outcome
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "غير محدد";
            var viewModel = MapToViewModel(user, role);

            // Validate only password-related fields
            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                viewModel.PasswordChangeError = "يرجى تعبئة جميع حقول كلمة المرور.";
                return View("Index", viewModel);
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                viewModel.PasswordChangeError = "كلمة المرور الجديدة وتأكيدها غير متطابقتين.";
                return View("Index", viewModel);
            }

            if (model.NewPassword!.Length < 6)
            {
                viewModel.PasswordChangeError = "كلمة المرور يجب أن تكون 6 أحرف على الأقل.";
                return View("Index", viewModel);
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword!,
                model.NewPassword!
            );

            if (result.Succeeded)
            {
                // Re-sign in to refresh the security stamp cookie
                await _signInManager.RefreshSignInAsync(user);
                _logger.LogInformation("User {UserId} changed their password successfully.", user.Id);

                viewModel.PasswordChangeSuccess = true;
                return View("Index", viewModel);
            }

            // Map Identity errors to Arabic-friendly messages
            viewModel.PasswordChangeError = BuildErrorMessage(result.Errors);
            return View("Index", viewModel);
        }

        // ─── Private Helpers ──────────────────────────────────────────────────

        private static ProfileViewModel MapToViewModel(ApplicationUser user, string role)
        {
            return new ProfileViewModel
            {
                FullName       = user.FullName       ?? string.Empty,
                Email          = user.Email          ?? string.Empty,
                PhoneNumber    = user.PhoneNumber,
                StudentCode    = user.StudentCode,
                EmployeeNumber = user.StudentCode,
                Role           = role
            };
        }

        private static string BuildErrorMessage(IEnumerable<IdentityError> errors)
        {
            var messages = errors.Select(e => e.Code switch
            {
                "PasswordMismatch"        => "كلمة المرور الحالية غير صحيحة.",
                "PasswordTooShort"        => "كلمة المرور قصيرة جداً.",
                "PasswordRequiresNonAlphanumeric" => "كلمة المرور تحتاج رمزاً خاصاً.",
                "PasswordRequiresDigit"   => "كلمة المرور تحتاج رقماً على الأقل.",
                "PasswordRequiresUpper"   => "كلمة المرور تحتاج حرفاً كبيراً على الأقل.",
                _                         => e.Description
            });

            return string.Join(" ", messages);
        }
    }
}
