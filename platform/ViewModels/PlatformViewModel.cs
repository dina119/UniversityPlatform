using platform.Models;
using System.ComponentModel.DataAnnotations;

namespace platform.ViewModels
{
    public class PlatformViewModel
    {
        public class JoinCourseViewModel
    {
        [Required(ErrorMessage = "كود الانضمام مطلوب")]
        [Display(Name = "كود الانضمام")]
        [StringLength(8, MinimumLength = 6, ErrorMessage = "يجب أن يكون الكود بين 6 و 8 أحرف")]
        public string JoinCode { get; set; }
    }
 

        public class TeacherDashboardViewModel
    {
        public string TeacherName { get; set; }
        public int ActiveCoursesCount { get; set; }
        public int TotalStudents { get; set; }
        public IList<Course> Courses { get; set; } = new List<Course>();
    }
 
    /// <summary>Form for creating a course and uploading initial files in one step.</summary>
    public class CreateCourseWithFilesViewModel
    {
        [Required(ErrorMessage = "عنوان المادة مطلوب")]
        [Display(Name = "عنوان المادة")]
        public string Title { get; set; }
 
        [Display(Name = "وصف المادة")]
        public string Description { get; set; }
    
           [Display(Name = "عدد ساعات المادة")]
        public int? CreditHours { get; set; }

 
        [Display(Name = "الملفات المرفقة")]
        public List<IFormFile> Files { get; set; }
    }
    }
}
