using QuizApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace QuizApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ListOfQuizzes.xaml
    /// </summary>
    public partial class ListOfQuizzes : Page
    {
        private QuizDBEntities _context;
        public ObservableCollection<Quizzes> QuizzesListData { get; set; }

        public ListOfQuizzes()
        {
            InitializeComponent();
            _context = new QuizDBEntities();
            LoadQuizzes();
        }

        private void LoadQuizzes()
        {
            try
            {
                // Загружаем викторины с подсчетом вопросов
                var quizzes = _context.Quizzes
                    .Where(q => q.IsActive == true || q.IsActive == null) // Обрабатываем NULL
                    .Include(q => q.Questions) // Загружаем связанные вопросы
                    .OrderByDescending(q => q.CreatedDate)
                    .ToList();

                QuizzesListData = new ObservableCollection<Quizzes>(quizzes);

                // Привязываем к ItemsControl
                QuizzesList.ItemsSource = QuizzesListData;

                // Проверяем есть ли данные
                NoQuizzesText.Visibility = QuizzesListData.Count == 0 ?
                    Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки викторин: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                // Если ошибка, показываем тестовые данные для разработки
                LoadTestData();
            }
        }

        private void LoadTestData()
        {
            QuizzesListData = new ObservableCollection<Quizzes>();

            // Создаем тестовые викторины
            for (int i = 1; i <= 3; i++)
            {
                var quiz = new Quizzes
                {
                    QuizId = i,
                    Title = $"Тест {i}",
                    Description = $"Описание теста {i}",
                    CreatedDate = DateTime.Now.AddDays(-i),
                    IsActive = true
                };

                // Создаем коллекцию вопросов для теста
                quiz.Questions = new System.Collections.Generic.HashSet<Questions>
                {
                    new Questions { QuestionId = i * 10 + 1 },
                    new Questions { QuestionId = i * 10 + 2 },
                    new Questions { QuestionId = i * 10 + 3 }
                };

                QuizzesListData.Add(quiz);
            }

            QuizzesList.ItemsSource = QuizzesListData;
            NoQuizzesText.Visibility = Visibility.Collapsed;
        }

        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                int quizId = Convert.ToInt32(button.Tag);

                // Ищем викторину в коллекции
                var quiz = QuizzesListData.FirstOrDefault(q => q.QuizId == quizId);
                if (quiz != null)
                {
                    // Переход на страницу прохождения викторины
                    NavigationService.Navigate(new Quiz(quizId, quiz.Title));
                }
                else
                {
                    MessageBox.Show("Викторина не найдена", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

    }
}

