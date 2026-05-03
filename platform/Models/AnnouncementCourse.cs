namespace platform.Models
{
    public class AnnouncementCourse
    {
        public int AnnouncementId { get; set; }
        public int CourseId { get; set; }

        // Navigation
        public virtual Announcement Announcement { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}
