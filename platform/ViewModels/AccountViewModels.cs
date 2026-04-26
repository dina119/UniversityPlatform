using Microsoft.AspNetCore.Mvc.Rendering;
using platform.Models;
using System.ComponentModel.DataAnnotations;

namespace LMS.ViewModels
{
    // ──────────────────────────────
    // Register
    // ──────────────────────────────


    // ──────────────────────────────
    // Login
    // ──────────────────────────────
    public class LoginViewModel
    {
        

         [Required(ErrorMessage ="رقم القيد مطلوب")]
        [Display(Name = "رقم القيد")]
        public string StudentCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "تذكرني")]
        public bool RememberMe { get; set; }
    }
}
