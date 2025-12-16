namespace QuizApp.Pages
{
    public class QuestionViewModel
    {
        public int QuestionId { get; set; }
        public int QuestionNumber { get; set; }
        public string QuestionText { get; set; }

        // Варианты ответов
        public string Answer1 { get; set; }
        public string Answer2 { get; set; }
        public string Answer3 { get; set; }
        public string Answer4 { get; set; }

        // Флаги правильных ответов
        public bool IsCorrectAnswer1 { get; set; }
        public bool IsCorrectAnswer2 { get; set; }
        public bool IsCorrectAnswer3 { get; set; }
        public bool IsCorrectAnswer4 { get; set; }
    }

}
