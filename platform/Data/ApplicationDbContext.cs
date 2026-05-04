using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using platform.Models;

namespace LMS.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
         public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<CourseContent> CourseContents { get; set; }
        public DbSet<Assignment>           Assignments           { get; set; }
        public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; }
        
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<AnnouncementCourse> AnnouncementCourses { get; set; }
        public DbSet<StudentQuestion> StudentQuestions { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Course → Teacher (one-to-many)
            builder.Entity<Course>()
                .HasOne(c => c.Teacher)
                .WithMany(u => u.TaughtCourses)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
 
            // Enrollment → Student (one-to-many)
            builder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
 
            // Enrollment → Course (one-to-many)
            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
 
         // CourseContent → Course (one-to-many)
            builder.Entity<CourseContent>()
                .HasOne(cc => cc.Course)
                .WithMany(c => c.Contents)
                .HasForeignKey(cc => cc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
 
            // Unique join code per course
            builder.Entity<Course>()
                .HasIndex(c => c.JoinCode)
                .IsUnique();
 
            // Prevent duplicate enrollments
            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.CourseId })
                .IsUnique();




     //--------------------------Assigment----------------------------------------------------




            // Assignment → Course ( عندما يحذف الكورس يحذف معاه الواجبات )
            builder.Entity<Assignment>()
                .HasOne(a => a.Course)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
 
            // Assignment → Teacher (لا cascade على المستخدم)
            builder.Entity<Assignment>()
                .HasOne(a => a.Teacher)
                .WithMany()
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
 
            // AssignmentSubmission → Assignment
            builder.Entity<AssignmentSubmission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);
 
            // AssignmentSubmission → Student
            builder.Entity<AssignmentSubmission>()
                .HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
 
            // Unique: طالب يُسلِّم مرة واحدة لكل واجب
            builder.Entity<AssignmentSubmission>()
                .HasIndex(s => new { s.AssignmentId, s.StudentId })
                .IsUnique();
 

             // --- Announcement ---
    builder.Entity<Announcement>(entity =>
    {
        entity.HasKey(a => a.Id);
        entity.Property(a => a.Title).IsRequired().HasMaxLength(200);
        entity.Property(a => a.Content).IsRequired();
        entity.Property(a => a.TeacherId).IsRequired();

        entity.HasOne(a => a.Teacher)
              .WithMany()
              .HasForeignKey(a => a.TeacherId)
              .OnDelete(DeleteBehavior.Restrict);
    });

    // --- AnnouncementCourse (composite PK) ---
    builder.Entity<AnnouncementCourse>(entity =>
    {
        entity.HasKey(ac => new { ac.AnnouncementId, ac.CourseId });

        entity.HasOne(ac => ac.Announcement)
              .WithMany(a => a.AnnouncementCourses)
              .HasForeignKey(ac => ac.AnnouncementId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(ac => ac.Course)
              .WithMany(c => c.AnnouncementCourses)   // add this nav prop to Course if missing
              .HasForeignKey(ac => ac.CourseId)
              .OnDelete(DeleteBehavior.Cascade);
    });


    builder.Entity<StudentQuestion>(entity =>
{
    entity.HasOne(q => q.Student)
          .WithMany()
          .HasForeignKey(q => q.StudentId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(q => q.Teacher)
          .WithMany()
          .HasForeignKey(q => q.TeacherId)
          .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(q => q.Course)
          .WithMany()
          .HasForeignKey(q => q.CourseId)
          .OnDelete(DeleteBehavior.Cascade);
});
                    }
                }
            }
