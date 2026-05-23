namespace platform.ViewModels
{
   
    public class TeacherAssignmentCourseViewModel
    {
        public int    CourseId          { get; set; }
        public string CourseName        { get; set; } = string.Empty;
        public string? CourseCode       { get; set; }   
        public int    AssignmentsCount  { get; set; }
        public int    PendingGradeCount { get; set; }   
    }
}
