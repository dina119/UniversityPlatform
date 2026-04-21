using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using static platform.ViewModels.PlatformViewModel;

namespace platform.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
 
        public CourseController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
 
        // GET: /Course/Index — list all courses (for teachers/admins)
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .ToListAsync();
 
            return View(courses);
        }
 
        // GET: /Course/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Teacher)
                .Include(c => c.Contents)
                .Include(c => c.Assignments)
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                
                .FirstOrDefaultAsync(c => c.Id == id);
 
            if (course == null)
                return NotFound();
 
            var currentUser = await _userManager.GetUserAsync(User);
 
            // Check student is enrolled or is the teacher
            bool isEnrolled = course.Enrollments.Any(e => e.StudentId == currentUser.Id);
            bool isTeacher = course.TeacherId == currentUser.Id;
 
            if (!isEnrolled && !isTeacher)
                return Forbid();
 
            return View(course);
        }
 
        // GET: /Course/Join
        public IActionResult Join()
        {
            return View(new JoinCourseViewModel());
        }
 
        // POST: /Course/Join
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(JoinCourseViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
 
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.JoinCode == model.JoinCode.Trim());
 
            if (course == null)
            {
                ModelState.AddModelError(nameof(model.JoinCode), "كود الانضمام غير صحيح.");
                return View(model);
            }
 
            var currentUser = await _userManager.GetUserAsync(User);
 
            bool alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.StudentId == currentUser.Id && e.CourseId == course.Id);
 
            if (alreadyEnrolled)
            {
                TempData["Info"] = "أنت مسجل بالفعل في هذه المادة.";
                return RedirectToAction("Index", "Student");
            }
 
            var enrollment = new Enrollment
            {
                StudentId = currentUser.Id,
                CourseId = course.Id,
                EnrolledAt = DateTime.UtcNow
            };
 
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
 
            TempData["Success"] = $"تم الانضمام إلى مادة \"{course.Title}\" بنجاح!";
            return RedirectToAction("Index", "Student");
        }
 
        // POST: /Course/Create  (Teacher only)
        [Authorize(Roles = "Teacher,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCourseWithFilesViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
 
            var teacher = await _userManager.GetUserAsync(User);
 
            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
               
                TeacherId = teacher.Id,
                JoinCode = GenerateJoinCode()
            };
 
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
 
            TempData["Success"] = $"تم إنشاء المادة. كود الانضمام: {course.JoinCode}";
            return RedirectToAction(nameof(Index));
        }
 
        [Authorize(Roles = "Teacher,Admin")]
        public IActionResult Create()
        {
            return View(new CreateCourseWithFilesViewModel());
        }
 
        // ── Helpers ──────────────────────────────────────────────
        private static string GenerateJoinCode()
        {
            return Guid.NewGuid().ToString("N")[..8].ToUpper();
        }
    }
}
