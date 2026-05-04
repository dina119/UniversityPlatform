using System.ComponentModel.DataAnnotations;

namespace platform.ViewModels.Q_A
{
    public class AnswerQuestionViewModel
    {
        [Required]
        public int QuestionId { get; set; }

        [Required(ErrorMessage = "الرجاء كتابة الرد")]
        public string AnswerText { get; set; }
    }
}
