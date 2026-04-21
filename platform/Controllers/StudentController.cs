using LMS.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;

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
    }
}
