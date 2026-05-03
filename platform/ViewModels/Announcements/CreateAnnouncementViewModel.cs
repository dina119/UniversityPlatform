using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace platform.ViewModels.Announcements
{
    public class CreateAnnouncementViewModel
    {
        [Required(ErrorMessage = "العنوان مطلوب")]
        [MaxLength(200, ErrorMessage = "العنوان يجب ألا يتجاوز 200 حرف")]
        [Display(Name = "العنوان")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "المحتوى مطلوب")]
        [Display(Name = "المحتوى")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "يجب اختيار مادة واحدة على الأقل")]
        [Display(Name = "المواد الدراسية")]
        public List<int> SelectedCourseIds { get; set; } = new();

        // Populated in GET, not posted
        public List<SelectListItem> Courses { get; set; } = new();
    }
}
