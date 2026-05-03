namespace platform.ViewModels.Announcements
{
    public class StudentAnnouncementViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public List<string> CourseNames { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
