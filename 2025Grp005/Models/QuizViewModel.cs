using System.Collections.Generic;

namespace _2025Grp005.Models
{
    public class QuizQuestionViewModel
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
        public string SelectedAnswer { get; set; } // Candidate’s choice
    }

    public class QuizViewModel
    {
        public int ApplicationId { get; set; }
        public List<QuizQuestionViewModel> Questions { get; set; }
    }
}
