using platform.Models;
using System.ComponentModel.DataAnnotations;
using static platform.Enums.Assignmentenums;

namespace platform.ViewModels
{
    // ── Teacher: Create / Edit ──────────────────────────────────────────────
    public class CreateAssignmentViewModel
    {
        [Required(ErrorMessage = "عنوان الواجب مطلوب")]
        [Display(Name = "عنوان الواجب")]
        public string Title { get; set; }
 
        [Required(ErrorMessage = "وصف الواجب مطلوب")]
        [Display(Name = "الوصف")]
        public string Description { get; set; }
 
        [Required(ErrorMessage = "نوع الواجب مطلوب")]
        [Display(Name = "نوع الواجب")]
        public AssignmentType Type { get; set; }
 
        [Display(Name = "ملف مرفق (اختياري)")]
        public IFormFile? AttachedFile { get; set; }
 
        [Required(ErrorMessage = "الدرجة القصوى مطلوبة")]
        [Range(1, 100, ErrorMessage = "يجب أن تكون بين 1 و 100")]
        [Display(Name = "الدرجة القصوى")]
        public int MaxGrade { get; set; } = 100;
 
        [Required(ErrorMessage = "تاريخ التسليم مطلوب")]
        [Display(Name = "تاريخ التسليم")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(7);
 
        // passed via route / hidden
        public int CourseId { get; set; }
        public string CourseName { get; set; }
    }
 
    // ── Teacher: Assignment List row ────────────────────────────────────────
    public class AssignmentListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public AssignmentType Type { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int SubmissionsCount { get; set; }
        public int GradedCount { get; set; }
        public bool IsOverdue => DateTime.Now > DueDate;
    }
 
    // ── Teacher: Submissions list for one assignment ────────────────────────
    public class AssignmentSubmissionsViewModel
    {
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public List<SubmissionRowViewModel> Submissions { get; set; } = new();
    }
 
    public class SubmissionRowViewModel
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public SubmissionStatus Status { get; set; }
        public int? Grade { get; set; }
        public DateTime SubmittedAt { get; set; }
        public bool IsLate { get; set; }
    }
 
    // ── Teacher: Grade submission ───────────────────────────────────────────
    public class GradeSubmissionViewModel
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; }
        public int MaxGrade { get; set; }
 
        public string StudentName { get; set; }
        public string? FilePath { get; set; }
        public string? TextAnswer { get; set; }
        public string? Link { get; set; }
        public DateTime SubmittedAt { get; set; }
        public bool IsLate { get; set; }
 
        [Required(ErrorMessage = "الدرجة مطلوبة")]
        [Range(0, 100, ErrorMessage = "الدرجة يجب أن تكون بين 0 و 100")]
        [Display(Name = "الدرجة")]
        public int Grade { get; set; }
 
        [Display(Name = "ملاحظات للطالب")]
        public string? Feedback { get; set; }
    }
 
    // ── Student: Assignment card ────────────────────────────────────────────
    public class StudentAssignmentViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public AssignmentType Type { get; set; }
        public string? AttachedFilePath { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsOverdue => DateTime.Now > DueDate;
 
        // null = لم يسلّم بعد
        public AssignmentSubmission? MySubmission { get; set; }
    }
 
    // ── Student: Submit ─────────────────────────────────────────────────────
    public class SubmitAssignmentViewModel
    {
        public int AssignmentId { get; set; }
        public string AssignmentTitle { get; set; }
        public string AssignmentDescription { get; set; }
        public AssignmentType Type { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsOverdue => DateTime.Now > DueDate;
 
        // existing submission (re-submit)
        public AssignmentSubmission? ExistingSubmission { get; set; }
 
        // input fields
        [Display(Name = "ملف الإجابة")]
        public IFormFile? UploadedFile { get; set; }
 
        [Display(Name = "إجابة نصية")]
        public string? TextAnswer { get; set; }
 
        [Display(Name = "رابط")]
        [Url(ErrorMessage = "الرابط غير صحيح")]
        public string? Link { get; set; }
    }
 
    // ── Student: Submission details ─────────────────────────────────────────
    public class SubmissionDetailsViewModel
    {
        public int SubmissionId { get; set; }
        public string AssignmentTitle { get; set; }
        public string AssignmentDescription { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }
 
        public string? FilePath { get; set; }
        public string? TextAnswer { get; set; }
        public string? Link { get; set; }
        public SubmissionStatus Status { get; set; }
        public int? Grade { get; set; }
        public string? Feedback { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime? GradedAt { get; set; }
        public bool IsLate { get; set; }
    }
}
