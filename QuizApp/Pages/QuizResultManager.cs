using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QuizApp.Pages
{
    internal class QuizResultManager

    {
        private static readonly string ResultsFilePath = "quiz_results.json";
        private static List<QuizResultRecord> _results;

        static QuizResultManager()
        {
            LoadResults();
        }

        private static void LoadResults()
        {
            try
            {
               
                if (File.Exists(ResultsFilePath))
                {
                    string json = File.ReadAllText(ResultsFilePath);
                    _results = JsonSerializer.Deserialize<List<QuizResultRecord>>(json) ?? new List<QuizResultRecord>();
                }
                else
                {
                    _results = new List<QuizResultRecord>();
                }
            
                
            }
            catch (Exception)
            {
                _results = new List<QuizResultRecord>();
            }
        }

        public static void AddResult(QuizResultRecord result)
        {
            result.ResultId = _results.Count > 0 ? _results.Max(r => r.ResultId) + 1 : 1;
            _results.Add(result);
            SaveResults();
        }
        public static void AddResult(int quizId, string quizTitle, int score, int totalQuestions, TimeSpan timeSpent)
        {
            var result = new QuizResultRecord
            {
                QuizId = quizId,
                QuizTitle = quizTitle,
                Score = score,
                TotalQuestions = totalQuestions,
                TimeSpent = timeSpent,
                CompletionDate = DateTime.Now
            };

            AddResult(result);
        }
        private static void SaveResults()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
                };
                
                string json = JsonSerializer.Serialize(_results, options);
                File.WriteAllText(ResultsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения результата: {ex.Message}");
            }
        }

    }
}