using LMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using platform.Models;
using System.Linq;
using System.Threading.Tasks;

namespace LMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        //private readonly UserManager<ApplicationUser> _userManager;
        //private readonly ApplicationDbContext _context;

        //public AdminController(
        //    UserManager<ApplicationUser> userManager,
        //    ApplicationDbContext context)
        //{
        //    _userManager = userManager;
        //    _context = context;
        //}

        //// ──────────────────────────────
        //// GET: /Admin/Dashboard
        //// ──────────────────────────────
        //public async Task<IActionResult> Dashboard()
        //{
        //    // يفضل استخدام _context للبحث المباشر والسريع
        //    var pendingCount = await _context.Users
        //        .CountAsync(u => u.Role == UserRole.Teacher && !u.IsApproved);

        //    ViewData["PendingCount"] = pendingCount;
        //    return View();
        //}

        //// ──────────────────────────────
        //// GET: /Admin/PendingTeachers
        //// ──────────────────────────────
        //public async Task<IActionResult> PendingTeachers()
        //{
        //    // 1. استخدام _context.Users لضمان عمل الـ Include بشكل سليم
        //    // 2. التعديل الأهم: OrderByDescending لظهور الطلبات الجديدة أولاً
        //    var pendingTeachers = await _context.Users
        //        .Include(u => u.Department)
        //        .Where(u => u.Role == UserRole.Teacher && !u.IsApproved)
        //        .OrderByDescending(u => u.CreatedAt) // 🔴 تم التصحيح هنا
        //        .ToListAsync();

        //    return View(pendingTeachers);
        //}

        //// ──────────────────────────────
        //// POST: /Admin/Approve/{id}
        //// ──────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Approve(string id)
        //{
        //    var user = await _userManager.FindByIdAsync(id);

        //    if (user is null || user.Role != UserRole.Teacher)
        //    {
        //        TempData["Error"] = "المستخدم غير موجود أو ليس أستاذاً.";
        //        return RedirectToAction(nameof(PendingTeachers));
        //    }

        //    user.IsApproved = true;
        //    var result = await _userManager.UpdateAsync(user);

        //    TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
        //        ? $"تمت الموافقة على حساب {user.FullName} بنجاح."
        //        : "حدث خطأ أثناء الموافقة على الحساب.";

        //    return RedirectToAction(nameof(PendingTeachers));
        //}

        //// ──────────────────────────────
        //// POST: /Admin/Reject/{id}
        //// ──────────────────────────────
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Reject(string id)
        //{
        //    var user = await _userManager.FindByIdAsync(id);

        //    if (user is null || user.Role != UserRole.Teacher)
        //    {
        //        TempData["Error"] = "المستخدم غير موجود أو ليس أستاذاً.";
        //        return RedirectToAction(nameof(PendingTeachers));
        //    }

        //    var fullName = user.FullName;
        //    var result = await _userManager.DeleteAsync(user);

        //    TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
        //        ? $"تم رفض وحذف حساب {fullName}."
        //        : "حدث خطأ أثناء رفض الحساب.";

        //    return RedirectToAction(nameof(PendingTeachers));
        //}
    }
}