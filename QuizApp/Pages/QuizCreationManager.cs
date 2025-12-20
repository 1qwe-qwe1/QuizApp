using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace QuizApp.Pages
{
    public static class QuizCreationManager
    {
        private static readonly string CreationsFilePath = "quiz_creations.json";
        private static List<QuizCreationRecord> _records;

        static QuizCreationManager()
        {
            LoadRecords();
        }

        private static void LoadRecords()
        {
            try
            {
                if (File.Exists(CreationsFilePath))
                {
                    string json = File.ReadAllText(CreationsFilePath);
                    _records = JsonSerializer.Deserialize<List<QuizCreationRecord>>(json) ?? new List<QuizCreationRecord>();
                }
                else
                {
                    _records = new List<QuizCreationRecord>();
                }
            }
            catch (Exception)
            {
                _records = new List<QuizCreationRecord>();
            }
        }

        public static void AddRecord(QuizCreationRecord record)
        {
            record.RecordId = _records.Count > 0 ? _records.Max(r => r.RecordId) + 1 : 1;
            _records.Add(record);
            SaveRecords();
        }

        public static void AddRecord(int quizId, string title, string description, DateTime createdDate, int questionCount)
        {
            var record = new QuizCreationRecord
            {
                QuizId = quizId,
                Title = title,
                Description = description,
                CreatedDate = createdDate,
                QuestionCount = questionCount
            };

            AddRecord(record);
        }

        private static void SaveRecords()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                
                string json = JsonSerializer.Serialize(_records, options);
                File.WriteAllText(CreationsFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения записей: {ex.Message}");
            }
        }

    }
}