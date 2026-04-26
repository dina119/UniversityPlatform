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
    [Authorize(Roles = "Student")]
    public class SubmissionController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions =
            { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };

        public SubmissionController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _db = db;
            _userManager = userManager;
            _env = env;
        }

        // ── GET: /Submission/CourseAssignments/{courseId} ────────────────────
        public async Task<IActionResult> CourseAssignments(int courseId)
        {
            var student = await _userManager.GetUserAsync(User);

            var enrolled = await _db.Enrollments
                .AnyAsync(e => e.CourseId == courseId && e.StudentId == student.Id);

            if (!enrolled) return Forbid();

            var course = await _db.Courses.FindAsync(courseId);
            if (course == null) return NotFound();

            var assignments = await _db.Assignments
                .Where(a => a.CourseId == courseId)
                .OrderByDescending(a => a.DueDate)
                .ToListAsync();

            var mySubmissions = await _db.AssignmentSubmissions
                .Where(s => s.StudentId == student.Id &&
                            s.Assignment.CourseId == courseId)
                .ToListAsync();

            var vm = assignments.Select(a => new StudentAssignmentViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Type = a.Type,
                AttachedFilePath = a.FilePath,
                MaxGrade = a.MaxGrade,
                DueDate = a.DueDate,
                CreatedAt = a.CreatedAt,
                MySubmission = mySubmissions.FirstOrDefault(s => s.AssignmentId == a.Id)
            }).ToList();

            ViewBag.CourseId = courseId;
            ViewBag.CourseName = course.Title;
            return View(vm);
        }

        // ── GET: /Submission/AllAssignments ──────────────────────────────────
        /// <summary>
        /// Global assignments page showing all assignments across all enrolled courses.
        /// Supports ?status=pending|late|submitted|graded for filtering.
        /// Supports ?sort=duedate (default) for ordering.
        /// </summary>
        public async Task<IActionResult> AllAssignments(string? status, string? sort)
        {
            var student = await _userManager.GetUserAsync(User);

            // 1. Fetch enrolled course IDs for this student (single query)
            var enrolledCourseIds = await _db.Enrollments
                .Where(e => e.StudentId == student.Id)
                .Select(e => e.CourseId)
                .ToListAsync();

            if (!enrolledCourseIds.Any())
            {
                ViewBag.ActiveFilter = status ?? "all";
                return View(new List<AllAssignmentsViewModel>());
            }

            // 2. Fetch assignments + course info in one query
            var assignments = await _db.Assignments
                .Where(a => enrolledCourseIds.Contains(a.CourseId))
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.CourseId,
                    CourseName = a.Course.Title,
                    a.DueDate,
                    a.MaxGrade
                })
                .ToListAsync();

            // 3. Fetch student's submissions for those assignments in one query
            var assignmentIds = assignments.Select(a => a.Id).ToList();
            var submissions = await _db.AssignmentSubmissions
                .Where(s => s.StudentId == student.Id && assignmentIds.Contains(s.AssignmentId))
                .Select(s => new
                {
                    s.AssignmentId,
                    s.Id,
                    s.Status,
                    s.Grade
                })
                .ToListAsync();

            var submissionMap = submissions.ToDictionary(s => s.AssignmentId);
            var now = DateTime.Now;

            // 4. Map to view-model with computed status
            var allItems = assignments.Select(a =>
            {
                submissionMap.TryGetValue(a.Id, out var sub);

                string computedStatus = sub switch
                {
                    { Status: SubmissionStatus.Graded } => "Graded",
                    { Status: SubmissionStatus.Submitted } => "Submitted",
                    _ when a.DueDate < now => "Late",
                    _ => "Pending"
                };

                return new AllAssignmentsViewModel
                {
                    AssignmentId = a.Id,
                    Title = a.Title,
                    CourseId = a.CourseId,
                    CourseName = a.CourseName,
                    DueDate = a.DueDate,
                    Status = computedStatus,
                    Grade = sub?.Grade,
                    MaxGrade = a.MaxGrade,
                    SubmissionId = sub?.Id
                };
            }).ToList();

            // 5. Apply status filter
            var filtered = string.IsNullOrWhiteSpace(status) || status == "all"
                ? allItems
                : allItems.Where(x => x.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();

            // 6. Sort (default: ascending due date so urgent items appear first)
            filtered = (sort?.ToLower()) switch
            {
                "duedate_desc" => filtered.OrderByDescending(x => x.DueDate).ToList(),
                _ => filtered.OrderBy(x => x.DueDate).ToList()
            };

            // 7. Pass counts for dashboard badges
            ViewBag.PendingCount = allItems.Count(x => x.Status == "Pending");
            ViewBag.LateCount = allItems.Count(x => x.Status == "Late");
            ViewBag.SubmittedCount = allItems.Count(x => x.Status == "Submitted");
            ViewBag.GradedCount = allItems.Count(x => x.Status == "Graded");
            ViewBag.ActiveFilter = status ?? "all";

            return View(filtered);
        }

        // ── GET: /Submission/Submit/{assignmentId} ───────────────────────────
        public async Task<IActionResult> Submit(int assignmentId)
        {
            var student = await _userManager.GetUserAsync(User);
            var assignment = await _db.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.Id == assignmentId);

            if (assignment == null) return NotFound();

            var enrolled = await _db.Enrollments
                .AnyAsync(e => e.CourseId == assignment.CourseId && e.StudentId == student.Id);

            if (!enrolled) return Forbid();

            var existing = await _db.AssignmentSubmissions
                .FirstOrDefaultAsync(s =>
                    s.AssignmentId == assignmentId && s.StudentId == student.Id);

            var vm = new SubmitAssignmentViewModel
            {
                AssignmentId = assignment.Id,
                AssignmentTitle = assignment.Title,
                AssignmentDescription = assignment.Description,
                Type = assignment.Type,
                MaxGrade = assignment.MaxGrade,
                DueDate = assignment.DueDate,
                ExistingSubmission = existing,
                TextAnswer = existing?.TextAnswer,
                Link = existing?.Link
            };

            return View(vm);
        }

        // ── POST: /Submission/Submit ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(SubmitAssignmentViewModel vm)
        {
            var student = await _userManager.GetUserAsync(User);
            var assignment = await _db.Assignments
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.Id == vm.AssignmentId);

            if (assignment == null) return NotFound();

            bool hasContent = vm.UploadedFile != null ||
                              !string.IsNullOrWhiteSpace(vm.TextAnswer) ||
                              !string.IsNullOrWhiteSpace(vm.Link);

            if (!hasContent)
            {
                ModelState.AddModelError("",
                    "يجب إرفاق ملف أو كتابة إجابة نصية أو إضافة رابط");
                return View(vm);
            }

            string? filePath = null;
            if (vm.UploadedFile != null)
            {
                filePath = await SaveFileAsync(vm.UploadedFile);
                if (filePath == null)
                {
                    ModelState.AddModelError("UploadedFile", "نوع الملف غير مسموح به");
                    return View(vm);
                }
            }

            var existing = await _db.AssignmentSubmissions
                .FirstOrDefaultAsync(s =>
                    s.AssignmentId == vm.AssignmentId && s.StudentId == student.Id);

            if (existing != null)
            {
                existing.FilePath = filePath ?? existing.FilePath;
                existing.TextAnswer = vm.TextAnswer;
                existing.Link = vm.Link;
                existing.Status = SubmissionStatus.Submitted;
                existing.SubmittedAt = DateTime.Now;
                existing.Grade = null;
                existing.Feedback = null;
                existing.GradedAt = null;
            }
            else
            {
                var submission = new AssignmentSubmission
                {
                    AssignmentId = vm.AssignmentId,
                    StudentId = student.Id,
                    FilePath = filePath,
                    TextAnswer = vm.TextAnswer,
                    Link = vm.Link,
                    SubmittedAt = DateTime.Now
                };
                _db.AssignmentSubmissions.Add(submission);
            }

            await _db.SaveChangesAsync();

            TempData["Success"] = "تم تسليم الواجب بنجاح";
            return RedirectToAction("CourseAssignments",
                new { courseId = assignment.CourseId });
        }

        // ── GET: /Submission/Details/{submissionId} ──────────────────────────
        public async Task<IActionResult> Details(int submissionId)
        {
            var student = await _userManager.GetUserAsync(User);

            var submission = await _db.AssignmentSubmissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s =>
                    s.Id == submissionId && s.StudentId == student.Id);

            if (submission == null) return NotFound();

            var vm = new SubmissionDetailsViewModel
            {
                SubmissionId = submission.Id,
                AssignmentTitle = submission.Assignment.Title,
                AssignmentDescription = submission.Assignment.Description,
                MaxGrade = submission.Assignment.MaxGrade,
                DueDate = submission.Assignment.DueDate,
                FilePath = submission.FilePath,
                TextAnswer = submission.TextAnswer,
                Link = submission.Link,
                Status = submission.Status,
                Grade = submission.Grade,
                Feedback = submission.Feedback,
                SubmittedAt = submission.SubmittedAt,
                GradedAt = submission.GradedAt,
                IsLate = submission.SubmittedAt > submission.Assignment.DueDate
            };

            return View(vm);
        }

        // ── Private ──────────────────────────────────────────────────────────
        private async Task<string?> SaveFileAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "uploads", "submissions");
            Directory.CreateDirectory(folder);

            var uniqueName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(folder, uniqueName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/submissions/{uniqueName}";
        }
    }
}