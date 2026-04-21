namespace platform.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

         // Navigation
        public ICollection<ApplicationUser> Users { get; set; }
        public ICollection<Course> Courses { get; set; }
    }
}
