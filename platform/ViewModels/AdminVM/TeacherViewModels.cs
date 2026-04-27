using System.ComponentModel.DataAnnotations;

namespace LMS.ViewModels.Admin
{
    // ── List ──────────────────────────────────────────────────────────────────

    public class TeacherListViewModel
    {
        public IEnumerable<TeacherRowDto> Teachers { get; set; } = [];
        public string? SearchTerm { get; set; }
    }

    public class TeacherRowDto
    {
        public string Id           { get; set; } = string.Empty;   // ApplicationUser.Id
        public string FullName     { get; set; } = string.Empty;
        public string? Code        { get; set; }                    // EmployeeCode
        public string Email        { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int    CourseCount  { get; set; }
    }

    // ── Create ────────────────────────────────────────────────────────────────

    public class TeacherCreateViewModel
    {
        [Required(ErrorMessage = "الاسم مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Display(Name = "كود الموظف")]
        public string? Code { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون 6 أحرف على الأقل.")]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "الرجاء اختيار القسم")]
        public int DepartmentId { get; set; }
    }

    // ── Edit ─────────────────────────────────────────────────────────────────

    public class TeacherEditViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "الاسم مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Display(Name = "كود الموظف")]
        public string? Code { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }
    }
}