using QuizApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Windows.Threading;

namespace QuizApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для Quiz.xaml
    /// </summary>
    public partial class Quiz : Page
    {
        private QuizDBEntities _context;
        private int _quizId;
        private string _quizTitle;
        private List<Questions> _questions;
        private int _currentQuestionIndex = 0;
        private int _score = 0;
        private Answers _selectedAnswer = null;
        private bool _answerChecked = false;

        // Таймер
        private DispatcherTimer _timer;
        private TimeSpan _timeElapsed;

        // Для перемешивания ответов
        private Random _random = new Random();

        public Quiz(int quizId, string quizTitle)
        {
            InitializeComponent();
            _quizId = quizId;
            _quizTitle = quizTitle;
            _context = new QuizDBEntities();

            InitializeTimer();
            LoadQuizData();
        }

        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timeElapsed = TimeSpan.Zero;
            UpdateTimerDisplay();
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timeElapsed = _timeElapsed.Add(TimeSpan.FromSeconds(1));
            UpdateTimerDisplay();
        }

        private void UpdateTimerDisplay()
        {
            TimerText.Text = _timeElapsed.ToString(@"mm\:ss");
        }

        private void LoadQuizData()
        {
            try
            {
                // Загружаем вопросы с ответами для этой викторины
                _questions = _context.Questions
                    .Where(q => q.QuizId == _quizId)
                    .Include(q => q.Answers)
                    .OrderBy(q => q.QuestionId)
                    .ToList();

                if (_questions == null || _questions.Count == 0)
                {
                    MessageBox.Show("В этой викторине нет вопросов", "Ошибка");
                    NavigationService.GoBack();
                    return;
                }

                LoadCurrentQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки вопросов: {ex.Message}", "Ошибка");
                NavigationService.GoBack();
            }
        }

        private void LoadCurrentQuestion()
        {
            if (_currentQuestionIndex >= _questions.Count) return;

            var currentQuestion = _questions[_currentQuestionIndex];

            // Устанавливаем текст вопроса
            QuestionText.Text = currentQuestion.QuestionText;

            // Обновляем номер вопроса
            QuestionNumberText.Text = $"Задание {_currentQuestionIndex + 1} из {_questions.Count}";

            // Очищаем предыдущие ответы
            AnswersPanel.Children.Clear();

            // Получаем и перемешиваем ответы
            var answers = currentQuestion.Answers.ToList();
            answers = ShuffleAnswers(answers);

            // Создаем RadioButton для каждого ответа
            foreach (var answer in answers)
            {
                var radioButton = new RadioButton
                {
                    Content = answer.AnswerText,
                    Tag = answer,
                    Margin = new Thickness(0, 5, 0, 5),
                    FontSize = 16,
                    Cursor = System.Windows.Input.Cursors.Hand,
                    GroupName = "Answers"
                };

                radioButton.Checked += AnswerRadioButton_Checked;

                AnswersPanel.Children.Add(radioButton);
            }

            // Сбрасываем состояние
            _selectedAnswer = null;
            _answerChecked = false;
            ResultMessage.Visibility = Visibility.Collapsed;
            NextButton.Content = _currentQuestionIndex == _questions.Count - 1 ? "Завершить" : "Далее";
            NextButton.IsEnabled = false;
        }

        private List<Answers> ShuffleAnswers(List<Answers> answers)
        {
            return answers.OrderBy(a => _random.Next()).ToList();
        }

        private void AnswerRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton radioButton && radioButton.IsChecked == true)
            {
                _selectedAnswer = radioButton.Tag as Answers;

                if (_selectedAnswer != null)
                {
                    CheckAnswer(_selectedAnswer);
                }
            }
        }

        private void CheckAnswer(Answers selectedAnswer)
        {
            _answerChecked = true;

            // Показываем результат
            ResultMessage.Visibility = Visibility.Visible;

            if (selectedAnswer.IsCorrect == true)
            {
                _score++;
                ResultText.Text = "Правильно! ✓";
                ResultText.Foreground = System.Windows.Media.Brushes.Green;
                ExplanationText.Text = "Вы выбрали правильный ответ.";
            }
            else
            {
                ResultText.Text = "Неправильно ✗";
                ResultText.Foreground = System.Windows.Media.Brushes.Red;

                // Находим правильный ответ
                var currentQuestion = _questions[_currentQuestionIndex];
                var correctAnswer = currentQuestion.Answers.FirstOrDefault(a => a.IsCorrect == true);

                ExplanationText.Text = correctAnswer != null
                    ? $"Правильный ответ: {correctAnswer.AnswerText}"
                    : "Нет правильного ответа";
            }

            NextButton.IsEnabled = true;

            // Блокируем RadioButton после выбора
            foreach (RadioButton rb in AnswersPanel.Children)
            {
                rb.IsEnabled = false;
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            // Если ответ еще не выбран
            if (_selectedAnswer == null && !_answerChecked)
            {
                MessageBox.Show("Пожалуйста, выберите ответ", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Переходим к следующему вопросу или завершаем
            _currentQuestionIndex++;

            if (_currentQuestionIndex < _questions.Count)
            {
                LoadCurrentQuestion();
            }
            else
            {
                // Викторина завершена
                _timer.Stop();
                ShowResults();
            }
        }

        private void ShowResults()
        {
            // Сохраняем результаты
            SaveResults();

            // Показываем окно результатов
            var percentage = _questions.Count > 0 ? (_score * 100.0 / _questions.Count) : 0;

            MessageBox.Show(
                $"Викторина завершена!\n\n" +
                $"Правильных ответов: {_score} из {_questions.Count}\n" +
                $"Результат: {percentage:0}%\n" +
                $"Затраченное время: {_timeElapsed:mm\\:ss}",
                "Результат",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Возвращаемся к списку викторин
            NavigationService.Navigate(new ListOfQuizzes());
        }

        private void SaveResults()
        {
            try
            {
                // Сохраняем в JSON
                var result = new QuizResult
                {
                    QuizId = _quizId,
                    QuizTitle = _quizTitle,
                    Score = _score,
                    TotalQuestions = _questions.Count,
                    TimeSpent = _timeElapsed,
                    CompletionDate = DateTime.Now
                };

                QuizResultManager.AddResult(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения результатов: {ex.Message}");
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
            _context?.Dispose();
        }
    }
}
