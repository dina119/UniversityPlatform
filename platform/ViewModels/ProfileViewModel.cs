// 📁 Path: ViewModels/ProfileViewModel.cs

using System.ComponentModel.DataAnnotations;

namespace YourLMS.ViewModels
{
    public class ProfileViewModel
    {
        // ─── Read-Only User Information ───────────────────────────────────────

        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "رقم الطالب")]
        public string? StudentCode { get; set; }

        [Display(Name = "رقم الموظف")]
        public string? EmployeeNumber { get; set; }

        [Display(Name = "الدور")]
        public string? Role { get; set; }

        // ─── Change Password Fields ────────────────────────────────────────────

        [Display(Name = "كلمة المرور الحالية")]
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [Display(Name = "كلمة المرور الجديدة")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل")]
        public string? NewPassword { get; set; }

        [Display(Name = "تأكيد كلمة المرور")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "كلمة المرور الجديدة وتأكيدها غير متطابقتين")]
        public string? ConfirmPassword { get; set; }

        // ─── UI State ─────────────────────────────────────────────────────────

        public bool PasswordChangeSuccess { get; set; }
        public string? PasswordChangeError { get; set; }
    }
}
