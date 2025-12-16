using QuizApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuizApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateQuiz.xaml
    /// </summary>
    public partial class CreateQuiz : Page
    {
        private QuizDBEntities _context;
        private ObservableCollection<QuestionViewModel> _questions;
        private int _questionCounter = 0;

        public CreateQuiz()
        {
            InitializeComponent();
            _context = new QuizDBEntities();
            _questions = new ObservableCollection<QuestionViewModel>();
            QuestionsItemsControl.ItemsSource = _questions;
            UpdateNoQuestionsMessage();
        }

        private void btnAddQuestion_Click(object sender, RoutedEventArgs e)
        {
            _questionCounter++;

            var newQuestion = new QuestionViewModel
            {
                QuestionId = _questionCounter,
                QuestionNumber = _questionCounter,
                QuestionText = "",
                Answer1 = "",
                Answer2 = "",
                Answer3 = "",
                Answer4 = "",
                IsCorrectAnswer1 = true, // Первый ответ правильный по умолчанию
                IsCorrectAnswer2 = false,
                IsCorrectAnswer3 = false,
                IsCorrectAnswer4 = false
            };

            _questions.Add(newQuestion);
            UpdateNoQuestionsMessage();

            // Прокручиваем к новому вопросу
            QuestionsScrollToEnd();
        }

        private void QuestionsScrollToEnd()
        {
            // Прокручиваем ScrollViewer к концу, чтобы новый вопрос был виден
            var scrollViewer = FindVisualChild<ScrollViewer>(this);
            if (scrollViewer != null)
            {
                scrollViewer.ScrollToEnd();
            }
        }

        private T FindVisualChild<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                if (child != null && child is T)
                    return (T)child;

                T childItem = FindVisualChild<T>(child);
                if (childItem != null) return childItem;
            }
            return null;
        }

        private void btnDeleteQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int questionId)
            {
                var questionToRemove = _questions.FirstOrDefault(q => q.QuestionId == questionId);
                if (questionToRemove != null)
                {
                    _questions.Remove(questionToRemove);

                    // Обновляем номера вопросов
                    int counter = 1;
                    foreach (var question in _questions)
                    {
                        question.QuestionNumber = counter++;
                    }
                    _questionCounter = _questions.Count;
                }
            }

            UpdateNoQuestionsMessage();
        }

        private void btnSaveQuiz_Click(object sender, RoutedEventArgs e)
        {
            // Проверка данных
            if (string.IsNullOrWhiteSpace(txtQuizTitle.Text))
            {
                MessageBox.Show("Введите название викторины.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtQuizTitle.Focus();
                return;
            }

            if (_questions.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один вопрос.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Проверка каждого вопроса
            for (int i = 0; i < _questions.Count; i++)
            {
                var question = _questions[i];

                if (string.IsNullOrWhiteSpace(question.QuestionText))
                {
                    MessageBox.Show($"Введите текст вопроса #{question.QuestionNumber}.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверка хотя бы одного правильного ответа
                if (!question.IsCorrectAnswer1 && !question.IsCorrectAnswer2 &&
                    !question.IsCorrectAnswer3 && !question.IsCorrectAnswer4)
                {
                    MessageBox.Show($"Выберите правильный ответ для вопроса #{question.QuestionNumber}.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверка заполненности ответов
                if (string.IsNullOrWhiteSpace(question.Answer1) ||
                    string.IsNullOrWhiteSpace(question.Answer2) ||
                    string.IsNullOrWhiteSpace(question.Answer3) ||
                    string.IsNullOrWhiteSpace(question.Answer4))
                {
                    MessageBox.Show($"Заполните все варианты ответов для вопроса #{question.QuestionNumber}.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            try
            {
                // Сохраняем в базу данных
                SaveQuizToDatabase();

                MessageBox.Show("Викторина успешно сохранена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Возвращаемся на главную
                NavigationService.Navigate(new ListOfQuizzes());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveQuizToDatabase()
        {
            // Создаем новую викторину
            var newQuiz = new Quizzes
            {
                Title = txtQuizTitle.Text.Trim(),
                Description = txtQuizDescription.Text.Trim(),
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            _context.Quizzes.Add(newQuiz);
            _context.SaveChanges(); // Сохраняем, чтобы получить QuizId

            // Добавляем вопросы
            foreach (var questionVM in _questions)
            {
                var newQuestion = new Questions
                {
                    QuizId = newQuiz.QuizId,
                    QuestionText = questionVM.QuestionText.Trim()
                };

                _context.Questions.Add(newQuestion);
                _context.SaveChanges(); // Сохраняем, чтобы получить QuestionId

                // Добавляем ответы
                AddAnswer(newQuestion.QuestionId, questionVM.Answer1.Trim(), questionVM.IsCorrectAnswer1);
                AddAnswer(newQuestion.QuestionId, questionVM.Answer2.Trim(), questionVM.IsCorrectAnswer2);
                AddAnswer(newQuestion.QuestionId, questionVM.Answer3.Trim(), questionVM.IsCorrectAnswer3);
                AddAnswer(newQuestion.QuestionId, questionVM.Answer4.Trim(), questionVM.IsCorrectAnswer4);
            }

            _context.SaveChanges();
        }

        private void AddAnswer(int questionId, string answerText, bool isCorrect)
        {
            var newAnswer = new Answers
            {
                QuestionId = questionId,
                AnswerText = answerText,
                IsCorrect = isCorrect
            };

            _context.Answers.Add(newAnswer);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Подтверждение отмены
            var result = MessageBox.Show("Вы уверены, что хотите отменить создание викторины? Все данные будут потеряны.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new ListOfQuizzes());
            }
        }

        private void UpdateNoQuestionsMessage()
        {
            NoQuestionsText.Visibility = _questions.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }
    }


}
