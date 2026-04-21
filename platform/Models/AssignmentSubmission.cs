using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static platform.Enums.Assignmentenums;

namespace platform.Models
{
    public class AssignmentSubmission
    {
        public int Id { get; set; }
 
        // ── Foreign Keys ──
        public int AssignmentId { get; set; }
 
        [Required]
        public string StudentId { get; set; }
 
        // ── Submission content (one is required) ──
        public string? FilePath { get; set; }
        public string? TextAnswer { get; set; }
        public string? Link { get; set; }
 
        // ── Status & Grading ──
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
 
        [Range(0, 100)]
        public int? Grade { get; set; }
 
        public string? Feedback { get; set; }
 
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
        public DateTime? GradedAt { get; set; }
 
        // ── Navigation ──
        [ForeignKey("AssignmentId")]
        public virtual Assignment Assignment { get; set; }
 
        [ForeignKey("StudentId")]
        public virtual ApplicationUser Student { get; set; }
    }
}
