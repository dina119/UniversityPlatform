namespace platform.ViewModels.Q_A
{
    public class QuestionListViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public string? AnswerText { get; set; }
        public string StudentName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AnsweredAt { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public bool IsAnswered => !string.IsNullOrEmpty(AnswerText);
    }
}
