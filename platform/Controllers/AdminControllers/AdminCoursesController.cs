using LMS.Data;
using LMS.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using platform.Models;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Courses/[action]")]
    public class AdminCoursesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminCoursesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Admin/Courses
        [HttpGet("/Admin/Courses")]
        public async Task<IActionResult> Index()
        {
            var courses = await _db.Courses
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .OrderBy(c => c.Title)
                .Select(c => new CourseRowDto
                {
                    Id              = c.Id,
                    Name            = c.Title,
                    Description     = c.Description,
                    CreditHours     = c.CreditHours,
                    TeacherName     = c.Teacher != null ? c.Teacher.FullName : "Unassigned",
                    EnrollmentCount = c.Enrollments.Count,
                     JoinCode=c.JoinCode
                })
                .ToListAsync();

            return View(new CourseListViewModel { Courses = courses });
        }

        // GET: Admin/Courses/Create
        public async Task<IActionResult> Create()
        {
            return View(new CourseCreateViewModel
            {
                Teachers = await GetTeacherSelectListAsync()
            });
        }

        // POST: Admin/Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Teachers = await GetTeacherSelectListAsync();
                return View(vm);
            }

            var course = new Course
            {
                Title       = vm.Name,
                Description = vm.Description,
                CreditHours = vm.CreditHours,
                TeacherId   = vm.TeacherId,
                  JoinCode= GenerateJoinCode()
                 
            };

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Course created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Courses/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course is null) return NotFound();

            return View(new CourseEditViewModel
            {
                Id          = course.Id,
                Name        = course.Title,
                Description = course.Description,
                CreditHours = course.CreditHours,
                TeacherId   = course.TeacherId,
                Teachers    = await GetTeacherSelectListAsync()
            });
        }

        // POST: Admin/Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseEditViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                vm.Teachers = await GetTeacherSelectListAsync();
                return View(vm);
            }

            var course = await _db.Courses.FindAsync(id);
            if (course is null) return NotFound();

            course.Title       = vm.Name;
            course.Description = vm.Description;
            course.CreditHours = vm.CreditHours;
            course.TeacherId   = vm.TeacherId;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Course updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Courses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _db.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null) return NotFound();

            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Course deleted successfully.";
            return RedirectToAction(nameof(Index));
        }


         private static string GenerateJoinCode()
        {
            return Guid.NewGuid().ToString("N")[..8].ToUpper();
        }
        // ────────────────────────────────────────────────────────────────────────
        private async Task<IEnumerable<SelectListItem>> GetTeacherSelectListAsync()
        {
            return await _db.Users
                .Where(u => u.Role == UserRole.Teacher)
                .OrderBy(t => t.FullName)
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text  = $"{t.FullName} ({t.StudentCode})"
                })
                .ToListAsync();
        }
    }
}
