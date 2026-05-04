using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using platform.ViewModels.Q_A;

namespace platform.Controllers
{
  [Authorize]
    public class QuestionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public QuestionController(ApplicationDbContext context,
                                  UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ─────────────────────────────────────────
        // STUDENT: GET /Question/MyQuestions
        // ─────────────────────────────────────────
        // ─────────────────────────────────────────
// STUDENT: GET /Question/MyQuestions
// ─────────────────────────────────────────
[HttpGet]
[Authorize(Roles = "Student")]
public async Task<IActionResult> MyQuestions(int? courseId)
{
    var studentId = _userManager.GetUserId(User);

    var availableCourses = await _context.Enrollments.Where(e=>e.StudentId==studentId)
        .Select(e => new { e.Course.Id, e.Course.Title })
        .ToListAsync();

    ViewBag.Courses = new SelectList(availableCourses, "Id", "Title", courseId);
    ViewBag.SelectedCourseId = courseId; 

    if (courseId == null || courseId == 0)
    {
        return View(new List<QuestionListViewModel>());
    }

    var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
    if (course != null)
    {
        ViewBag.CourseName = course.Title;
    }

    var questions = await _context.StudentQuestions
        .Where(q => q.StudentId == studentId && q.CourseId == courseId)
        .Include(q => q.Course)
        .OrderByDescending(q => q.CreatedAt)
        .Select(q => new QuestionListViewModel
        {
            QuestionId   = q.Id,
            QuestionText = q.QuestionText,
            AnswerText   = q.AnswerText,
            CourseName   = q.Course.Title,
            CourseId     = q.CourseId,
            CreatedAt    = q.CreatedAt,
            AnsweredAt   = q.AnsweredAt
        })
        .ToListAsync();

    return View(questions);
}

        // ─────────────────────────────────────────
        // STUDENT: POST /Question/Ask
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Ask(AskQuestionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "الرجاء كتابة سؤالك قبل الإرسال.";
                return RedirectToAction("Details", "Course", new { id = model.CourseId });
            }

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == model.CourseId);

            if (course == null) return NotFound();

            var question = new StudentQuestion
            {
                QuestionText = model.QuestionText.Trim(),
                StudentId    = _userManager.GetUserId(User),
                TeacherId    = course.TeacherId,
                CourseId     = model.CourseId,
                CreatedAt    = DateTime.UtcNow
            };

            _context.StudentQuestions.Add(question);
            await _context.SaveChangesAsync();
             ViewBag.CourseId = course.Id;
            TempData["Success"] = "تم إرسال سؤالك بنجاح. سيتم الرد عليك قريباً.";
            return RedirectToAction("MyQuestions", "Question",new { courseId = question.CourseId });
        }

        // ─────────────────────────────────────────
        // TEACHER: GET /Question/CourseQuestions/5
        [HttpGet]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> CourseQuestions(int? courseId)
        {
            var teacherId = _userManager.GetUserId(User);

            var teacherCourses = await _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .Select(c => new { c.Id, c.Title })
                .ToListAsync();

            ViewBag.Courses = new SelectList(teacherCourses, "Id", "Title", courseId);
            ViewBag.SelectedCourseId = courseId;

          
            if (courseId == null || courseId == 0)
            {
                return View(new List<QuestionListViewModel>());
            }

            var isMyCourse = teacherCourses.Any(c => c.Id == courseId);
            if (!isMyCourse) return Forbid();

            var course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == courseId);
            if (course != null)
            {
                ViewBag.CourseName = course.Title;
            }

            var questions = await _context.StudentQuestions
                .Where(q => q.CourseId == courseId)
                .Include(q => q.Student)
                .OrderByDescending(q => q.CreatedAt)
                .Select(q => new QuestionListViewModel
                {
                    QuestionId   = q.Id,
                    QuestionText = q.QuestionText,
                    AnswerText   = q.AnswerText,
                    StudentName  = q.Student.FullName ?? q.Student.UserName,
                    CourseId     = q.CourseId,
                    CourseName   = course.Title,
                    CreatedAt    = q.CreatedAt,
                    AnsweredAt   = q.AnsweredAt
                })
                .ToListAsync();

            return View(questions);
        }

        // ─────────────────────────────────────────
        // TEACHER: POST /Question/Answer
        // ─────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Answer(AnswerQuestionViewModel model)
        {
            var teacherId = _userManager.GetUserId(User);

            var question = await _context.StudentQuestions
                .FirstOrDefaultAsync(q => q.Id == model.QuestionId
                                       && q.TeacherId == teacherId);

            if (question == null) return Forbid();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "الرجاء كتابة ردك قبل الإرسال.";
                return RedirectToAction(nameof(CourseQuestions),
                                        new { courseId = question.CourseId });
            }

            question.AnswerText = model.AnswerText.Trim();
            question.AnsweredAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم إرسال ردك بنجاح.";
            return RedirectToAction(nameof(CourseQuestions),
                                    new { courseId = question.CourseId });
        }
    }
}
