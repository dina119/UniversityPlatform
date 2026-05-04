using System.ComponentModel.DataAnnotations;

namespace platform.ViewModels.Q_A
{
    public class AskQuestionViewModel
    {
        [Required]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "الرجاء كتابة سؤالك")]
        [MaxLength(1000, ErrorMessage = "السؤال طويل جداً")]
        [Display(Name = "سؤالك")]
        public string QuestionText { get; set; }
    }
}
