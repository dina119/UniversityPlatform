using Microsoft.AspNetCore.Mvc.Rendering;
using platform.Models;
using System.ComponentModel.DataAnnotations;

namespace LMS.ViewModels
{

    // ──────────────────────────────
    // Login
    // ──────────────────────────────
    public class LoginViewModel
    {
        
         [Required]
        public UserRole Role { get; set; }

        // للطالب
        public string? StudentCode { get; set; }

        // للمدرس / الادمن
        public string? Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
