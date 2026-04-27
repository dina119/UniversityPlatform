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
    [Route("Admin/Enrollments/[action]")]
    public class AdminEnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminEnrollmentsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Admin/Enrollments
        [HttpGet("/Admin/Enrollments")]
        public async Task<IActionResult> Index(int? courseId)
        {
            var query = _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsQueryable();

            if (courseId.HasValue)
                query = query.Where(e => e.CourseId == courseId.Value);

            var enrollments = await query
                .OrderByDescending(e => e.EnrolledAt)
                .Select(e => new EnrollmentRowDto
                {
                    Id          = e.Id,
                    StudentName = e.Student.FullName,
                    StudentCode = e.Student.StudentCode,
                    CourseName  = e.Course.Title,
                    EnrolledAt  = e.EnrolledAt
                })
                .ToListAsync();

            var vm = new EnrollmentListViewModel
            {
                Enrollments  = enrollments,
                CourseFilter = courseId,
                Courses      = await GetCourseSelectListAsync()
            };

            return View(vm);
        }

        // GET: Admin/Enrollments/Create
        public async Task<IActionResult> Create()
        {
            return View(new EnrollmentCreateViewModel
            {
                Students = await GetStudentSelectListAsync(),
                Courses  = await GetCourseSelectListAsync()
            });
        }

        // POST: Admin/Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EnrollmentCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Students = await GetStudentSelectListAsync();
                vm.Courses  = await GetCourseSelectListAsync();
                return View(vm);
            }

            // Prevent duplicate enrollment
            bool alreadyEnrolled = await _db.Enrollments.AnyAsync(e =>
                e.StudentId == vm.StudentId && e.CourseId == vm.CourseId);

            if (alreadyEnrolled)
            {
                ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected course.");
                vm.Students = await GetStudentSelectListAsync();
                vm.Courses  = await GetCourseSelectListAsync();
                return View(vm);
            }

            _db.Enrollments.Add(new Enrollment
            {
                StudentId  = vm.StudentId,
                CourseId   = vm.CourseId,
                EnrolledAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            TempData["Success"] = "Student enrolled successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Enrollments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var enrollment = await _db.Enrollments.FindAsync(id);
            if (enrollment is null) return NotFound();

            _db.Enrollments.Remove(enrollment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "Enrollment removed successfully.";
            return RedirectToAction(nameof(Index));
        }

        // ────────────────────────────────────────────────────────────────────────
        private async Task<IEnumerable<SelectListItem>> GetStudentSelectListAsync()
        {
            return await _db.Users.Where(u => u.Role == UserRole.Student)
                .OrderBy(s => s.FullName)
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text  = $"{s.FullName} ({s.StudentCode})"
                })
                .ToListAsync();
        }

        private async Task<IEnumerable<SelectListItem>> GetCourseSelectListAsync()
        {
            return await _db.Courses
                .OrderBy(c => c.Title)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text  = c.Title
                })
                .ToListAsync();
        }
    }
}
