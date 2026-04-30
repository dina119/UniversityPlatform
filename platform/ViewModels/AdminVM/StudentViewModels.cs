using platform.Models;
using System.ComponentModel.DataAnnotations;

namespace LMS.ViewModels.Admin
{
    // ── List ──────────────────────────────────────────────────────────────────

    public class StudentListViewModel
    {
        public IEnumerable<StudentRowDto> Students { get; set; } = [];
        public string? SearchTerm       { get; set; }
        public string? DepartmentFilter { get; set; }
        public IEnumerable<string> Departments { get; set; } = [];
    }

    public class StudentRowDto
    {
        public string Id           { get; set; } = string.Empty;   // ApplicationUser.Id (string)
        public string FullName     { get; set; } = string.Empty;
        public string? Code        { get; set; }                    // StudentCode
        public string Email        { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Department  { get; set; }
    }

    // ── Create ────────────────────────────────────────────────────────────────

    public class StudentCreateViewModel
    {
        [Required(ErrorMessage = "الاسم مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Display(Name = "رقم الطالب")]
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

    public class StudentEditViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "الاسم مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "الاسم الكامل")]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(50)]
        [Display(Name = "رقم الطالب")]
        public string? Code { get; set; }

        [Display(Name = "القسم الأكاديمي")]
        public string Department { get; set; } // يجب أن تكون string

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "رقم الهاتف")]
        public string? PhoneNumber { get; set; }
    }
}