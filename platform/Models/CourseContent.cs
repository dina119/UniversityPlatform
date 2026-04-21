using System.ComponentModel.DataAnnotations;

namespace platform.Models
{
    public class CourseContent
    {
public int Id { get; set; }
 
        [Required(ErrorMessage = "عنوان الملف مطلوب")]
        [Display(Name = "العنوان")]
        public string Title { get; set; }
 
        [Display(Name = "اسم الملف الأصلي")]
        public string FileName { get; set; }
 
        /// <summary>Relative web path e.g. /uploads/3/abc_file.pdf</summary>
        [Display(Name = "مسار الملف")]
        public string FilePath { get; set; }
 
        [Display(Name = "نوع الملف")]
        public string FileType { get; set; }
 
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
 
        [Required]
        public int CourseId { get; set; }
 
        // Navigation property
        public Course Course { get; set; }
    }
}
