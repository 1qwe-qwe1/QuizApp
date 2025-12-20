using System;
using System.Collections.Generic;

namespace QuizApp.Pages
{
    public class QuizResultRecord
    {
        public int ResultId { get; set; }
        public int QuizId { get; set; }
        public string QuizTitle { get; set; }
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public TimeSpan TimeSpent { get; set; }
        public DateTime CompletionDate { get; set; }
        public double Percentage => TotalQuestions > 0 ? (Score * 100.0 / TotalQuestions) : 0;
    }

}