using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LMS.ViewModels.Admin
{
    public class EnrollmentListViewModel
    {
        public IEnumerable<EnrollmentRowDto> Enrollments { get; set; } = [];
        public int? CourseFilter { get; set; }
        public IEnumerable<SelectListItem> Courses { get; set; } = [];
    }

    public class EnrollmentRowDto
    {
        public int      Id          { get; set; }
        public string   StudentName { get; set; } = string.Empty;
        public string?  StudentCode { get; set; }
        public string   CourseName  { get; set; } = string.Empty;
        public DateTime EnrolledAt  { get; set; }
    }

    public class EnrollmentCreateViewModel
    {
        [Required(ErrorMessage = "???? ??????.")]
        [Display(Name = "??????")]
        public string StudentId { get; set; } = string.Empty;    // ApplicationUser.Id

        [Required(ErrorMessage = "???? ??????.")]
        [Display(Name = "?????? ????????")]
        public int CourseId { get; set; }

        public IEnumerable<SelectListItem> Students { get; set; } = [];
        public IEnumerable<SelectListItem> Courses  { get; set; } = [];
    }
}