namespace platform.Models
{
    public class Announcement
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string TeacherId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ApplicationUser Teacher { get; set; } = null!;
        public virtual ICollection<AnnouncementCourse> AnnouncementCourses { get; set; } = new List<AnnouncementCourse>();
    }
}
