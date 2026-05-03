using System.ComponentModel.DataAnnotations;

namespace platform.Models
{
    public class Course
    {
        public int Id { get; set; }
 
        [Required(ErrorMessage = "عنوان المادة مطلوب")]
        [Display(Name = "عنوان المادة")]
        public string Title { get; set; }
 
        [Display(Name = "وصف المادة")]
        public string Description { get; set; }
 
        [Required]
        public string TeacherId { get; set; }

        [Display(Name ="رقم المادة")]
        [Required]
        public string? CourseNumber { get; set; }= new string('0', 6);

        [Display(Name ="عدد الساعات")]
        [Required]
        public int? CreditHours { get; set; }
 
        [Display(Name = "كود الانضمام")]
        public string JoinCode { get; set; }
 
        // Navigation properties
        public ApplicationUser Teacher { get; set; }
        public virtual ICollection<AnnouncementCourse> AnnouncementCourses { get; set; } = new List<AnnouncementCourse>();
        public ICollection<Enrollment> Enrollments { get; set; }  = new List<Enrollment>();
         public ICollection<CourseContent> Contents { get; set; } = new List<CourseContent>();
        public ICollection<Assignment> Assignments { get; set; }  = new List<Assignment>();
    }
}
