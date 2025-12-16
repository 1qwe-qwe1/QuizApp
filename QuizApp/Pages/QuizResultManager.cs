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
        private static List<QuizResult> _results;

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
                    _results = JsonSerializer.Deserialize<List<QuizResult>>(json) ?? new List<QuizResult>();
                }
                else
                {
                    _results = new List<QuizResult>();
                }
            }
            catch (Exception)
            {
                _results = new List<QuizResult>();
            }
        }

        public static void AddResult(QuizResult result)
        {
            result.ResultId = _results.Count > 0 ? _results.Max(r => r.ResultId) + 1 : 1;
            _results.Add(result);
            SaveResults();
        }

        private static void SaveResults()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_results, options);
                File.WriteAllText(ResultsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving results: {ex.Message}");
            }
        }

        public static List<QuizResult> GetAllResults()
        {
            return new List<QuizResult>(_results);
        }
    }
}