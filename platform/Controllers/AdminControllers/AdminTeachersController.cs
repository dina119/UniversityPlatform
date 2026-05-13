using LMS.Data;
using LMS.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using platform.Models;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Teachers/[action]")]
    public class AdminTeachersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;

        public AdminTeachersController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        private async Task<List<ApplicationUser>> GetTeachersAsync()
            => (await _userManager.GetUsersInRoleAsync("Teacher")).ToList();

        // GET /Admin/Teachers
        [HttpGet("/Admin/Teachers")]
        public async Task<IActionResult> Index(string? search)
        {
            var teachers = await GetTeachersAsync();

            if (!string.IsNullOrWhiteSpace(search))
                teachers = teachers.Where(t =>
                    t.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (t.StudentCode != null && t.StudentCode.Contains(search, StringComparison.OrdinalIgnoreCase))
                ).ToList();

            // Load course counts in one query
            var teacherIds   = teachers.Select(t => t.Id).ToList();
            var courseCounts = await _db.Courses
                .Where(c => c.TeacherId != null && teacherIds.Contains(c.TeacherId))
                .GroupBy(c => c.TeacherId!)
                .Select(g => new { TeacherId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.TeacherId, x => x.Count);

            var vm = new TeacherListViewModel
            {
                Teachers = teachers.Select(t => new TeacherRowDto
                {
                    Id          = t.Id,
                    FullName    = t.FullName,
                    Code        = t.StudentCode,
                    Email       = t.Email ?? string.Empty,
                    PhoneNumber = t.PhoneNumber,
                    CourseCount = courseCounts.GetValueOrDefault(t.Id, 0)
                }),
                SearchTerm = search
            };

            return View(vm);
        }

        // GET /Admin/Teachers/Create
        public IActionResult Create() { 
            ViewBag.Departments = new SelectList(_db.Departments, "Id", "Name");

           return  View(new TeacherCreateViewModel());
            }

        // POST /Admin/Teachers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeacherCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new ApplicationUser
            {
                UserName    = vm.Email,
                Email       = vm.Email,
                FullName    = vm.FullName,
                StudentCode      = vm.Code,
                PhoneNumber = vm.PhoneNumber,
                DepartmentId = vm.DepartmentId,
                 Role=UserRole.Teacher
                
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Teacher");

            TempData["Success"] = $"?? ????? ??????? {vm.FullName} ?????.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Admin/Teachers/Edit/id
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null || !await _userManager.IsInRoleAsync(user, "Teacher"))
                return NotFound();

            return View(new TeacherEditViewModel
            {
                Id          = user.Id,
                FullName    = user.FullName,
                Code        = user.StudentCode,
                Email       = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber
            });
        }

        // POST /Admin/Teachers/Edit/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, TeacherEditViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByIdAsync(id);
            if (user is null || !await _userManager.IsInRoleAsync(user, "Teacher"))
                return NotFound();

            user.FullName    = vm.FullName;
            user.StudentCode     = vm.Code;
            user.Email       = vm.Email;
            user.UserName    = vm.Email;
            user.PhoneNumber = vm.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);
                return View(vm);
            }

            TempData["Success"] = "?? ????? ?????? ??????? ?????.";
            return RedirectToAction(nameof(Index));
        }

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(string id)
{
    var user = await _userManager.FindByIdAsync(id);
    if (user is null || !await _userManager.IsInRoleAsync(user, "Teacher"))
        return NotFound();

    try
    {
        // 1. فك ارتباط المقررات (نجعل المعلم مجهول للحفاظ على الكورس)
        var teacherCourses = await _db.Courses.Where(c => c.TeacherId == id).ToListAsync();
        foreach (var course in teacherCourses)
        {
            course.TeacherId = null;
        }

        // 2. مسح إعلانات المعلم
        var teacherAnnouncements = await _db.Announcements.Where(a => a.TeacherId == id).ToListAsync();
        if (teacherAnnouncements.Any())
        {
            _db.Announcements.RemoveRange(teacherAnnouncements);
        }

        // 3. مسح واجبات المعلم (ملاحظة: هذا سيحذف تسليمات الطلاب المرتبطة بهذه الواجبات)
        var teacherAssignments = await _db.Assignments.Where(a => a.TeacherId == id).ToListAsync();
        if (teacherAssignments.Any())
        {
            _db.Assignments.RemoveRange(teacherAssignments);
        }

        // 4. مسح تفاعل المعلم مع أسئلة الطلاب
        var teacherQuestions = await _db.StudentQuestions.Where(q => q.TeacherId == id).ToListAsync();
        if (teacherQuestions.Any())
        {
            _db.StudentQuestions.RemoveRange(teacherQuestions);
        }

        // 5. الأهم: حفظ كل عمليات التنظيف هذه في الداتابيز أولاً قبل حذف المعلم
        await _db.SaveChangesAsync(); 

        // 6. الآن قاعدة البيانات لا تملك أي شيء يربطها بهذا المعلم، سيتم الحذف بنجاح تام!
        var result = await _userManager.DeleteAsync(user);

        if (result.Succeeded)
            TempData["Success"] = "تم حذف الأستاذ بنجاح، وتم تنظيف النظام من إعلاناته وواجباته.";
        else
            TempData["Error"] = "حدث خطأ داخلي في UserManager أثناء الحذف.";
    }
    catch (Exception ex)
    {
        // إذا حدث خطأ سنرى رسالة واضحة بدلاً من الانهيار
        TempData["Error"] = "حدث خطأ غير متوقع أثناء محاولة تنظيف بيانات المعلم.";
    }

    return RedirectToAction(nameof(Index));
}
}
}