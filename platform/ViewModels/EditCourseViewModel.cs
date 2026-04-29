using System.ComponentModel.DataAnnotations;

namespace platform.ViewModels
{
    public class EditCourseViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "عنوان المادة مطلوب")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "يجب أن يكون العنوان بين 3 و 150 حرفاً")]
        [Display(Name = "عنوان المادة")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "الوصف لا يتجاوز 1000 حرف")]
        [Display(Name = "وصف المادة")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "عدد الساعات مطلوب")]
        [Range(1, 12, ErrorMessage = "عدد الساعات يجب أن يكون بين 1 و 12")]
        [Display(Name = "عدد الساعات")]
        public int? CreditHours { get; set; }
    }
}
