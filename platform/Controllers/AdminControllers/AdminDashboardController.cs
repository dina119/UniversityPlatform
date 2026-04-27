using LMS.Data;
using LMS.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;


namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;

        public AdminDashboardController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        [HttpGet("/Admin")]
        [HttpGet("/Admin/Dashboard")]
        public async Task<IActionResult> Index()
        {
            // Count users by role using UserManager (reads AspNetUserRoles)
            var allUsers   = await _userManager.Users.ToListAsync();

            var studentCount = 0;
            var teacherCount = 0;
            foreach (var u in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(u);
                if (roles.Contains("Student")) studentCount++;
                if (roles.Contains("Teacher")) teacherCount++;
            }

            var vm = new AdminDashboardViewModel
            {
                TotalStudents = studentCount,
                TotalTeachers = teacherCount,
                TotalCourses  = await _db.Courses.CountAsync()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetChartsData()
        {
            // 1. ???????? ??? ??????? (??? 6 ????)
            var last6Months = DateTime.Now.AddMonths(-5); // ???? ???? 6 ???? ?????? ????? ??????
    
            // ????? ??? ?????? ???? ????? ?? ?? ???
            var monthlyEnrollments = await _db.Users
                .Where(u => u.Role == UserRole.Student && u.CreatedAt >= last6Months)
                .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new 
                { 
                    Month = g.Key.Month.ToString() + "/" + g.Key.Year.ToString(), 
                    Count = g.Count() 
                })
                .ToListAsync();

            // 2. ???????? ????? ?????? ??? ?????? (???? 5 ???? ????? ????? ?????)
            var coursesDistribution = await _db.Courses
                .Select(c => new 
                { 
                    CourseName = c.Title, 
                    StudentCount = c.Enrollments.Count() // ??????? ???? ????? Enrollments
                })
                .Where(c => c.StudentCount > 0)
                .OrderByDescending(c => c.StudentCount)
                .Take(5) // ???? ???? 5 ???? ?? ???? ????? ??????? ?????? ????
                .ToListAsync();

            // ???? ???????? ????? JSON
            return Json(new 
            { 
                MonthlyData = monthlyEnrollments, 
                CoursesData = coursesDistribution 
            });
        }
    }
}