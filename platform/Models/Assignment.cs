using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static platform.Enums.Assignmentenums;

namespace platform.Models
{
    public class Assignment
    {
        public int Id { get; set; }
 
        [Required(ErrorMessage = "عنوان الواجب المطلوب")]
        [MaxLength(200)]
        public string Title { get; set; }
 
        [Required(ErrorMessage = "وصف الواجب المطلوب")]
        public string? Description { get; set; }
 
        [Required]
        public AssignmentType Type { get; set; }
 
        public string? FilePath { get; set; }
 
        [Range(1, 50, ErrorMessage = "الدرجة القصوى يجب أن تكون بين 1 و 100")]
        public int MaxGrade { get; set; }
 
        [Required(ErrorMessage = "تاريخ التسليم مطلوب")]
        public DateTime DueDate { get; set; }
 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
 
        // ── Foreign Keys ──
        public int CourseId { get; set; }
 
        [Required]
        public string TeacherId { get; set; }
 
        // ── Navigation ──
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
 
        [ForeignKey("TeacherId")]
        public virtual ApplicationUser Teacher { get; set; }
 
        public virtual ICollection<AssignmentSubmission> Submissions { get; set; }
            = new List<AssignmentSubmission>();
    }
}
