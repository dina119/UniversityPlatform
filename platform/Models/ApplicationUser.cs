using Microsoft.AspNetCore.Identity;

namespace platform.Models
{
    public enum UserRole
    {
        Student,
        Teacher,
        Admin
    }


    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string StudentCode { get; set; } = string.Empty;
        public UserRole Role { get; set; }
         public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
       
         // Navigation properties
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Course> TaughtCourses { get; set; } = new List<Course>();
    }
}
