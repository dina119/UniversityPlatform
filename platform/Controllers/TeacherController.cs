using platform.ViewModels;
using LMS.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using static platform.ViewModels.PlatformViewModel;
using ClosedXML.Excel;

namespace platform.Controllers
{
    public class TeacherController : Controller
    {
      private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
 
        public TeacherController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }
 
        // ── GET /Teacher/Index  ── Teacher Dashboard ──────────────────
        public async Task<IActionResult> Index()
        {
            var teacher = await _userManager.GetUserAsync(User);
 
            var courses = await _context.Courses
                .Where(c => c.TeacherId == teacher.Id)
                .Include(c => c.Enrollments)
                .Include(c => c.Contents)
                .ToListAsync();
 
            var vm = new TeacherDashboardViewModel
            {
                TeacherName = teacher.FullName ?? teacher.UserName,
                Courses = courses,
                TotalStudents = courses.Sum(c => c.Enrollments.Count),
                ActiveCoursesCount = courses.Count
            };
 
            return View(vm);
        }

        // ── GET /Teacher/Cources  ── Teacher Cources ──────────────────
        public async Task<IActionResult> TeacherCources()
        {
            var teacher = await _userManager.GetUserAsync(User);
 
            var courses = await _context.Courses
                .Where(c => c.TeacherId == teacher.Id)
                .Include(c => c.Enrollments)
                .Include(c => c.Contents)
                .ToListAsync();

            return View(courses);
        }
 
        // ── GET /Teacher/CreateCourse ──────────────────────────────────
        public IActionResult CreateCourse()
        {
            return View(new CreateCourseWithFilesViewModel());
        }
 
        // ── POST /Teacher/CreateCourse ─────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCourse(CreateCourseWithFilesViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
 
            var teacher = await _userManager.GetUserAsync(User);
 
            // 1. Create the course
            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                  CreditHours=model.CreditHours,

                TeacherId = teacher.Id,
                JoinCode = GenerateJoinCode()
            };
 
            _context.Courses.Add(course);
            await _context.SaveChangesAsync(); // get course.Id
 
            // 2. Handle uploaded files
            if (model.Files != null && model.Files.Count > 0)
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads", course.Id.ToString());
                Directory.CreateDirectory(uploadDir);
 
                foreach (var file in model.Files)
                {
                    if (file.Length == 0) continue;
 
                    var safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                    var fullPath = Path.Combine(uploadDir, safeFileName);
 
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                        await file.CopyToAsync(stream);
 
                    var content = new CourseContent
                    {
                        Title = Path.GetFileNameWithoutExtension(file.FileName),
                        FileName = file.FileName,
                        FilePath = $"/uploads/{course.Id}/{safeFileName}",
                        FileType = Path.GetExtension(file.FileName).TrimStart('.').ToUpper(),
                        CourseId = course.Id,
                        UploadedAt = DateTime.UtcNow
                    };
 
                    _context.CourseContents.Add(content);
                }
 
                await _context.SaveChangesAsync();
            }
 
            TempData["Success"] = $"تم إنشاء المادة \"{course.Title}\" بنجاح! كود الانضمام: {course.JoinCode}";
            return RedirectToAction(nameof(Index));
        }
 
        // ── GET /Teacher/CourseDetails/5 ──────────────────────────────
        public async Task<IActionResult> CourseDetails(int id)
        {
            var teacher = await _userManager.GetUserAsync(User);
 
            var course = await _context.Courses
                .Include(c => c.Contents)
                .Include(c => c.Enrollments)
                .Include(c=>c.Assignments)
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);
 
            if (course == null) return NotFound();
 
            return View(course);
        }

        
        public async Task<IActionResult> CourseStudents(int id)
        {
            var teacher = await _userManager.GetUserAsync(User);
 
            var course = await _context.Courses
                
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.Student)
                .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);
 
            if (course == null) return NotFound();
 
            return View(course);
        }


        // الأكشن الجديد لتصدير الإكسيل
public async Task<IActionResult> ExportStudentsToExcel(int id)
{
    var teacher = await _userManager.GetUserAsync(User);
    var course = await _context.Courses
        .Include(c => c.Enrollments)
            .ThenInclude(e => e.Student)
        .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);

    if (course == null) return NotFound();

    using (var workbook = new XLWorkbook())
    {
        // إنشاء ورقة العمل وجعلها من اليمين لليسار
        var worksheet = workbook.Worksheets.Add("سجل الطلاب");
        worksheet.RightToLeft = true;

        // تصميم العناوين (Headers)
        worksheet.Cell(1, 1).Value = "اسم الطالب";
        worksheet.Cell(1, 2).Value = "البريد الإلكتروني";
        worksheet.Cell(1, 3).Value = "تاريخ الانضمام";
        worksheet.Cell(1, 4).Value = "الحالة";

        var headerRange = worksheet.Range("A1:D1");
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#335495");
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // تعبئة البيانات
        int row = 2;
        foreach (var enrollment in course.Enrollments.OrderByDescending(e => e.EnrolledAt))
        {
            worksheet.Cell(row, 1).Value = enrollment.Student?.FullName ?? enrollment.Student?.UserName;
            worksheet.Cell(row, 2).Value = enrollment.Student?.Email;
            worksheet.Cell(row, 3).Value = enrollment.EnrolledAt.ToString("dd/MM/yyyy");
            worksheet.Cell(row, 4).Value = "نشط";
            
            worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            row++;
        }

        // ضبط عرض الأعمدة تلقائياً
        worksheet.Columns().AdjustToContents();

        // تحويل الملف إلى Stream وإرساله للمستخدم
        using (var stream = new MemoryStream())
        {
            workbook.SaveAs(stream);
            var content = stream.ToArray();
            var fileName = $"Students_{course.Title}_{DateTime.Now:yyyyMMdd}.xlsx";
            
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
 
        // ── POST /Teacher/UploadFile ── Add file to existing course ───
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(int courseId, IFormFile file)
        {
            var teacher = await _userManager.GetUserAsync(User);
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId && c.TeacherId == teacher.Id);
 
            if (course == null) return NotFound();
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "يرجى اختيار ملف صالح.";
                return RedirectToAction(nameof(CourseDetails), new { id = courseId });
            }
 
            var uploadDir = Path.Combine(_env.WebRootPath, "uploads", courseId.ToString());
            Directory.CreateDirectory(uploadDir);
 
            var safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var fullPath = Path.Combine(uploadDir, safeFileName);
 
            using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);
 
            _context.CourseContents.Add(new CourseContent
            {
                Title = Path.GetFileNameWithoutExtension(file.FileName),
                FileName = file.FileName,
                FilePath = $"/uploads/{courseId}/{safeFileName}",
                FileType = Path.GetExtension(file.FileName).TrimStart('.').ToUpper(),
                CourseId = courseId,
                UploadedAt = DateTime.UtcNow
            });
 
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم رفع الملف بنجاح.";
            return RedirectToAction(nameof(CourseDetails), new { id = courseId });
        }
 
     // ═══════════════════════════════════════════════════════════════
// ADD to TeacherController.cs  — only new / fixed methods shown
// ═══════════════════════════════════════════════════════════════

// ── GET /Teacher/EditCourse/{id} ──────────────────────────────
public async Task<IActionResult> EditCourse(int id)
{
    var teacher = await _userManager.GetUserAsync(User);
    if (teacher is null) return Challenge();

    var course = await _context.Courses
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);

    if (course is null) return NotFound();

    var vm = new EditCourseViewModel
    {
        Id          = course.Id,
        Title       = course.Title,
        Description = course.Description,
        CreditHours = course.CreditHours
    };

    return View(vm);
}

// ── POST /Teacher/EditCourse/{id} ─────────────────────────────
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EditCourse(int id, EditCourseViewModel model)
{
    // Guard: route id must match model id
    if (id != model.Id) return BadRequest();

    if (!ModelState.IsValid)
        return View(model);

    var teacher = await _userManager.GetUserAsync(User);
    if (teacher is null) return Challenge();

    // Always re-fetch from DB; never trust client-submitted entity
    var course = await _context.Courses
        .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);

    if (course is null) return NotFound();

    // Apply only the editable fields
    course.Title       = model.Title.Trim();
    course.Description = model.Description?.Trim();
    course.CreditHours = model.CreditHours;

    await _context.SaveChangesAsync();

    TempData["Success"] = $"تم تعديل المادة \"{course.Title}\" بنجاح.";
    return RedirectToAction(nameof(Index));
}

// ── POST /Teacher/DeleteCourse/{id} ───────────────────────────
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteCourse(int id)
{
    var teacher = await _userManager.GetUserAsync(User);
    if (teacher is null) return Challenge();

    var course = await _context.Courses
        .Include(c => c.Contents)
        .Include(c => c.Enrollments)
        .FirstOrDefaultAsync(c => c.Id == id && c.TeacherId == teacher.Id);

    if (course is null) return NotFound();

    // Delete physical files folder for this course
    var folderPath = Path.Combine(_env.WebRootPath, "uploads", id.ToString());
    if (Directory.Exists(folderPath))
        Directory.Delete(folderPath, recursive: true);

    _context.Courses.Remove(course);   // cascades Contents & Enrollments via EF config
    await _context.SaveChangesAsync();

    TempData["Success"] = $"تم حذف المادة \"{course.Title}\" بنجاح.";
    return RedirectToAction(nameof(Index));
}
        // ── Helpers ───────────────────────────────────────────────────
        private static string GenerateJoinCode() =>
            Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}
