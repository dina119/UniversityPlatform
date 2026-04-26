namespace platform.ViewModels
{
    /// <summary>
    /// Represents a single assignment row in the global All-Assignments view.
    /// </summary>
    public class AllAssignmentsViewModel
    {
        public int AssignmentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Computed status: "Pending" | "Late" | "Submitted" | "Graded"
        /// </summary>
        public string Status { get; set; } = string.Empty;

        public decimal? Grade { get; set; }
        public decimal? MaxGrade { get; set; }

        /// <summary>
        /// Submission ID for linking to the Details page (null if not submitted).
        /// </summary>
        public int? SubmissionId { get; set; }
    }
}
