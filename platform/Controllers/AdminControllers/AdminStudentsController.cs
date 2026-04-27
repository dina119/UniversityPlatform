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
    [Route("Admin/Students/[action]")]
    public class AdminStudentsController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminStudentsController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ?? Helper ?????????????????????????????????????????????
        private async Task<List<ApplicationUser>> GetStudentsAsync()
        {
            return await _context.Users
                .Include(u => u.Department)
                .Where(u => u.Role == UserRole.Student)
                .ToListAsync();
        }

        // ?? GET: /Admin/Students ???????????????????????????????
        [HttpGet("/Admin/Students")]
        public async Task<IActionResult> Index(string? search, string? department)
        {
            var students = await GetStudentsAsync();

            // ?? Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                students = students.Where(s =>
                    (!string.IsNullOrEmpty(s.FullName) &&
                     s.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||

                    (!string.IsNullOrEmpty(s.StudentCode) &&
                     s.StudentCode.Contains(search, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // ?? Filter by department (FIX null exception ???)
            if (!string.IsNullOrWhiteSpace(department))
            {
                students = students.Where(s =>
                    s.Department != null &&
                    s.Department.Name == department
                ).ToList();
            }

            // ?? Departments list (unique)
            var departments = students
                .Where(s => s.Department != null)
                .Select(s => s.Department!)
                .Distinct()
                .OrderBy(d => d.Name)
                .ToList();

            var vm = new StudentListViewModel
            {
                Students = students.Select(s => new StudentRowDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Code = s.StudentCode,
                    Email = s.Email ?? "",
                     Department=s.Department != null ? s.Department.Name : "—",
                    PhoneNumber = s.PhoneNumber
                }).ToList(),

                SearchTerm = search,
                DepartmentFilter = department, // ? ??? ???? syntax error
                Departments = departments.Select(d => d.Name).ToList()
            };

            return View(vm);
        }

        // ?? GET: Create ???????????????????????????????????????
        [HttpGet]
public IActionResult Create()
{
    // ????? ??????? ?? ?????? ??? ??????? ?? ??? ViewBag
    // ?????? ?? ???? ??????? ???? ???? Departments
    ViewBag.Departments = new SelectList(_context.Departments, "Id", "Name");
    
    return View(new StudentCreateViewModel());
}

        // ?? POST: Create ?????????????????????????????????????
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new ApplicationUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                FullName = vm.FullName,
                StudentCode = vm.Code,
                PhoneNumber = vm.PhoneNumber,
                 DepartmentId = vm.DepartmentId,
            };

            var result = await _userManager.CreateAsync(user, vm.Password);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError("", err.Description);

                return View(vm);
            }

            await _userManager.AddToRoleAsync(user, "Student");

            TempData["Success"] = $"?? ????? ?????? {vm.FullName} ?????.";
            return RedirectToAction(nameof(Index));
        }

        // ?? GET: Edit ????????????????????????????????????????
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _context.Users
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || user.Role != UserRole.Student)
                return NotFound();

            return View(new StudentEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Code = user.StudentCode,
                Department = user.Department,
               
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber
            });
        }

        // ?? POST: Edit ???????????????????????????????????????
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, StudentEditViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            var user = await _context.Users
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null || user.Role != UserRole.Student)
                return NotFound();

            user.FullName = vm.FullName;
            user.StudentCode = vm.Code;
            user.Department = vm.Department;
            user.Email = vm.Email;
            user.UserName = vm.Email;
            user.PhoneNumber = vm.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError("", err.Description);

                return View(vm);
            }

            TempData["Success"] = "?? ????? ?????? ?????? ?????.";
            return RedirectToAction(nameof(Index));
        }

        // ?? POST: Delete ?????????????????????????????????????
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null || user.Role != UserRole.Student)
                return NotFound();

            await _userManager.DeleteAsync(user);

            TempData["Success"] = "?? ??? ?????? ?????.";
            return RedirectToAction(nameof(Index));
        }
    }
}