using System;

namespace QuizApp.Pages
{
    public class QuizCreationRecord
    {
        public int RecordId { get; set; }
        public int QuizId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public int QuestionCount { get; set; }
    }

}