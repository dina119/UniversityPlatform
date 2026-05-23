using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using platform.ViewModels;
using static platform.Enums.Assignmentenums;

namespace platform.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class AssignmentController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions =
            { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };

        public AssignmentController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }

        // ── GET: /Assignment/MyCourses ───────────────────────────────────────────────
public async Task<IActionResult> MyCourses()
{
    var teacher = await _userManager.GetUserAsync(User);
 
    var courses = await _db.Courses
        .Where(c => c.TeacherId == teacher.Id)
        .Select(c => new TeacherAssignmentCourseViewModel
        {
            CourseId    = c.Id,
            CourseName  = c.Title,                 
            AssignmentsCount  = c.Assignments.Count,
            PendingGradeCount = c.Assignments
                .SelectMany(a => a.Submissions)
                .Count(s => s.Status == SubmissionStatus.Submitted)
        })
        .OrderBy(c => c.CourseName)
        .ToListAsync();
 
    return View(courses);
}

        // ── GET: /Assignment/Index/{courseId} ────────────────────────────────
        public async Task<IActionResult> Index(int courseId)
        {
            var teacher = await _userManager.GetUserAsync(User);

            var course = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.TeacherId == teacher.Id);

            if (course == null) return NotFound();

            var assignments = await _db.Assignments
                .Where(a => a.CourseId == courseId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new AssignmentListItemViewModel
                {
                    Id = a.Id,
                    Title = a.Title,
                    Type = a.Type,
                    MaxGrade = a.MaxGrade,
                    DueDate = a.DueDate,
                    CreatedAt = a.CreatedAt,
                    SubmissionsCount = a.Submissions.Count,
                    GradedCount = a.Submissions.Count(s => s.Status == SubmissionStatus.Graded)
                })
                .ToListAsync();

            ViewBag.CourseId = courseId;
            ViewBag.CourseName = course.Title;
            return View(assignments);
        }

        // ── GET: /Assignment/Create/{courseId} ───────────────────────────────
        public async Task<IActionResult> Create(int courseId)
        {
            var teacher = await _userManager.GetUserAsync(User);
            var course = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.TeacherId == teacher.Id);

            if (course == null) return NotFound();

            var vm = new CreateAssignmentViewModel
            {
                CourseId = courseId,
                CourseName = course.Title
            };
            return View(vm);
        }

        // ── POST: /Assignment/Create ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAssignmentViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var teacher = await _userManager.GetUserAsync(User);
            string? filePath = null;

            if (vm.AttachedFile != null)
            {
                var result = await SaveFileAsync(vm.AttachedFile);
                if (result == null)
                {
                    ModelState.AddModelError("AttachedFile", "نوع الملف غير مسموح به");
                    return View(vm);
                }
                filePath = result;
            }

            var assignment = new Assignment
            {
                Title = vm.Title,
                Description = vm.Description,
                Type = vm.Type,
                FilePath = filePath,
                MaxGrade = vm.MaxGrade,
                DueDate = vm.DueDate,
                CourseId = vm.CourseId,
                TeacherId = teacher.Id
            };

            _db.Assignments.Add(assignment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم إنشاء الواجب بنجاح";
            return RedirectToAction("Index", new { courseId = vm.CourseId });
        }

        // ── GET: /Assignment/Details/{id} — view all submissions ────────────
        public async Task<IActionResult> Details(int id)
        {
            var teacher = await _userManager.GetUserAsync(User);

            var assignment = await _db.Assignments
                .Include(a => a.Course)
                .Include(a => a.Submissions)
                    .ThenInclude(s => s.Student)
                .FirstOrDefaultAsync(a => a.Id == id && a.TeacherId == teacher.Id);

            if (assignment == null) return NotFound();

            var vm = new AssignmentSubmissionsViewModel
            {
                AssignmentId = assignment.Id,
                AssignmentTitle = assignment.Title,
                MaxGrade = assignment.MaxGrade,
                DueDate = assignment.DueDate,
                CourseId = assignment.CourseId,
                CourseName = assignment.Course.Title,
                Submissions = assignment.Submissions.Select(s => new SubmissionRowViewModel
                {
                    Id = s.Id,
                    StudentName = s.Student.FullName,
                    StudentEmail = s.Student.Email,
                    Status = s.Status,
                    Grade = s.Grade,
                    SubmittedAt = s.SubmittedAt,
                    IsLate = s.SubmittedAt > assignment.DueDate
                }).OrderByDescending(s => s.SubmittedAt).ToList()
            };

            return View(vm);
        }

        // ── GET: /Assignment/GradeSubmission/{submissionId} ──────────────────
        public async Task<IActionResult> GradeSubmission(int submissionId)
        {
            var teacher = await _userManager.GetUserAsync(User);

            var submission = await _db.AssignmentSubmissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s =>
                    s.Id == submissionId && s.Assignment.TeacherId == teacher.Id);

            if (submission == null) return NotFound();

            var vm = new GradeSubmissionViewModel
            {
                SubmissionId = submission.Id,
                AssignmentId = submission.AssignmentId,
                AssignmentTitle = submission.Assignment.Title,
                MaxGrade = submission.Assignment.MaxGrade,
                StudentName = submission.Student.FullName,
                FilePath = submission.FilePath,
                TextAnswer = submission.TextAnswer,
                Link = submission.Link,
                SubmittedAt = submission.SubmittedAt,
                IsLate = submission.SubmittedAt > submission.Assignment.DueDate,
                Grade = submission.Grade ?? 0,
                Feedback = submission.Feedback
            };

            return View(vm);
        }

        // ── POST: /Assignment/GradeSubmission ────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GradeSubmission(GradeSubmissionViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var teacher = await _userManager.GetUserAsync(User);

            var submission = await _db.AssignmentSubmissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s =>
                    s.Id == vm.SubmissionId && s.Assignment.TeacherId == teacher.Id);

            if (submission == null) return NotFound();

            if (vm.Grade > submission.Assignment.MaxGrade)
            {
                ModelState.AddModelError("Grade",
                    $"الدرجة لا يمكن أن تتجاوز الدرجة القصوى ({submission.Assignment.MaxGrade})");
                return View(vm);
            }

            submission.Grade = vm.Grade;
            submission.Feedback = vm.Feedback;
            submission.Status = SubmissionStatus.Graded;
            submission.GradedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تصحيح الواجب بنجاح";
            return RedirectToAction("Details", new { id = submission.AssignmentId });
        }

        // ── DELETE: /Assignment/Delete/{id} ──────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _userManager.GetUserAsync(User);
            var assignment = await _db.Assignments
                .FirstOrDefaultAsync(a => a.Id == id && a.TeacherId == teacher.Id);

            if (assignment == null) return NotFound();

            var courseId = assignment.CourseId;
            _db.Assignments.Remove(assignment);
            await _db.SaveChangesAsync();

            TempData["Success"] = "تم حذف الواجب";
            return RedirectToAction("Index", new { courseId });
        }

        // ── Private helper ───────────────────────────────────────────────────
        private async Task<string?> SaveFileAsync(Microsoft.AspNetCore.Http.IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "uploads", "assignments");
            Directory.CreateDirectory(folder);

            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(folder, uniqueName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/assignments/{uniqueName}";
        }
    }
}
