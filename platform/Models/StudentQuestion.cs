using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace platform.Models
{
    public class StudentQuestion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "نص السؤال مطلوب")]
        [MaxLength(1000)]
        public string QuestionText { get; set; }

        public string? AnswerText { get; set; }

        [Required]
        public string StudentId { get; set; }

        [Required]
        public string TeacherId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AnsweredAt { get; set; }

        // Navigation
        [ForeignKey("StudentId")]
        public ApplicationUser Student { get; set; }

        [ForeignKey("TeacherId")]
        public ApplicationUser Teacher { get; set; }

        public Course Course { get; set; }
    }
}
