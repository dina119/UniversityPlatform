using System.ComponentModel.DataAnnotations;

namespace platform.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
 
        [Required]
        public string StudentId { get; set; }
 
        [Required]
        public int CourseId { get; set; }
 
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
 
        // Navigation properties
        public ApplicationUser Student { get; set; }
        public Course Course { get; set; }
    }
}
