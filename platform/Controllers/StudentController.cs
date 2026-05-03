using LMS.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using platform.ViewModels.Announcements;
using static platform.Enums.Assignmentenums;

namespace platform.Controllers
{
    public class StudentController : Controller
    {
       private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
 
        public StudentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
 
        // GET: /Student/Index — student dashboard
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
 
            var enrolledCourses = await _context.Enrollments
                .Where(e => e.StudentId == currentUser.Id)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Contents)
                .Select(e => e.Course)
                .ToListAsync();
 
            ViewBag.StudentName = currentUser.FullName ?? currentUser.UserName;

          
var enrolledCourseIds = await _context.Enrollments
    .Where(e => e.StudentId == currentUser.Id)
    .Select(e => e.CourseId)
    .ToListAsync();
 
// 2. All assignments for those courses (single query)
var allAssignments = await _context.Assignments
    .Where(a => enrolledCourseIds.Contains(a.CourseId))
    .Select(a => new { a.Id, a.DueDate })
    .ToListAsync();
 
var allAssignmentIds = allAssignments.Select(a => a.Id).ToList();
 
// 3. Student's submissions (single query)
var mySubmissions = await _context.AssignmentSubmissions
    .Where(s => s.StudentId == currentUser.Id && allAssignmentIds.Contains(s.AssignmentId))
    .Select(s => new { s.AssignmentId, s.Status })
    .ToListAsync();
 
var submissionMap = mySubmissions.ToDictionary(s => s.AssignmentId, s => s.Status);
var now = DateTime.Now;
 
// 4. Compute counts
int pendingCount = allAssignments.Count(a =>
    !submissionMap.ContainsKey(a.Id) && a.DueDate >= now);
 
int lateCount = allAssignments.Count(a =>
    !submissionMap.ContainsKey(a.Id) && a.DueDate < now);
 
int gradedCount = mySubmissions.Count(s =>
    s.Status == SubmissionStatus.Graded);
 
ViewBag.PendingAssignments = pendingCount;
ViewBag.LateAssignments    = lateCount;
ViewBag.GradedAssignments  = gradedCount;
 
            return View(enrolledCourses);
        }

         // GET: /Student/Index — student Cources
        public async Task<IActionResult> StudentCources()
        {
            var currentUser = await _userManager.GetUserAsync(User);
 
            var enrolledCourses = await _context.Enrollments
                .Where(e => e.StudentId == currentUser.Id)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Contents)
                .Select(e => e.Course)
                .ToListAsync();
            return View(enrolledCourses);
        }
 
        // GET: /Student/CourseDetails/5
        public async Task<IActionResult> CourseDetails(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
 
            // Verify enrollment
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == currentUser.Id && e.CourseId == id);
 
            if (enrollment == null)
                return Forbid();
 
            var course = await _context.Courses
                .Include(c => c.Teacher)
                .Include(c => c.Contents)
                .FirstOrDefaultAsync(c => c.Id == id);
 
            if (course == null)
                return NotFound();
 
            return View(course);
        }

        [HttpGet]
public async Task<IActionResult> Announcements()
{
    var studentId = _userManager.GetUserId(User);
    if (studentId == null) return Unauthorized();

    // Get all course IDs the student is enrolled in
    var enrolledCourseIds = await _context.Enrollments   // adjust to your enrollment entity name
        .Where(e => e.StudentId == studentId)
        .Select(e => e.CourseId)
        .ToListAsync();

    if (!enrolledCourseIds.Any())
        return View(new List<StudentAnnouncementViewModel>());

    // Fetch announcements that target at least one enrolled course
    var announcements = await _context.Announcements
        .Where(a => a.AnnouncementCourses.Any(ac => enrolledCourseIds.Contains(ac.CourseId)))
        .Include(a => a.Teacher)
        .Include(a => a.AnnouncementCourses)
            .ThenInclude(ac => ac.Course)
        .OrderByDescending(a => a.CreatedAt)
        .Select(a => new StudentAnnouncementViewModel
        {
            Title       = a.Title,
            Content     = a.Content,
            TeacherName = a.Teacher.FullName ?? a.Teacher.UserName ?? "أستاذ",
            CreatedAt   = a.CreatedAt,
            CourseNames = a.AnnouncementCourses
                           .Where(ac => enrolledCourseIds.Contains(ac.CourseId))
                           .Select(ac => ac.Course.Title)
                           .ToList()
        })
        .ToListAsync();

    return View(announcements);
}
    }
}
