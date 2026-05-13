using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LMS.ViewModels.Admin
{
    // ── List ──────────────────────────────────────────────────────────────────

    public class CourseListViewModel
    {
        public IEnumerable<CourseRowDto> Courses { get; set; } = [];
    }

    public class CourseRowDto
    {
        public int    Id              { get; set; }
        public string Name            { get; set; } = string.Empty;
        public string? Description    { get; set; }
        public int?    CreditHours     { get; set; }
        public string JoinCode { get;set;}
        public string TeacherName     { get; set; } = "غير محدد";
        public int    EnrollmentCount { get; set; }
    }

    // ── Create ────────────────────────────────────────────────────────────────

    public class CourseCreateViewModel
    {
        [Required(ErrorMessage = "اسم المادة مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "اسم المادة")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [Required]
        [Range(1, 10)]
        [Display(Name = "عدد الساعات")]
        public int CreditHours { get; set; } = 3;

      

        [Display(Name = "الأستاذ المسؤول")]
        public string? TeacherId { get; set; }       // ApplicationUser.Id

        public IEnumerable<SelectListItem> Teachers { get; set; } = [];
    }

    // ── Edit ─────────────────────────────────────────────────────────────────

    public class CourseEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المادة مطلوب.")]
        [MaxLength(150)]
        [Display(Name = "اسم المادة")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [Required]
        [Range(1, 10)]
        [Display(Name = "عدد الساعات")]
        public int? CreditHours { get; set; }

        [Display(Name = "الأستاذ المسؤول")]
        public string? TeacherId { get; set; }

        public IEnumerable<SelectListItem> Teachers { get; set; } = [];
    }
}