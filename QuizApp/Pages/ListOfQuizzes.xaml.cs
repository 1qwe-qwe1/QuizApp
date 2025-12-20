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
                var quizzes = _context.Quizzes
                    .Where(q => q.IsActive == true || q.IsActive == null)
                    .Include(q => q.Questions) 
                    .OrderByDescending(q => q.CreatedDate)
                    .ToList();

                QuizzesListData = new ObservableCollection<Quizzes>(quizzes);

                QuizzesList.ItemsSource = QuizzesListData;

                NoQuizzesText.Visibility = QuizzesListData.Count == 0 ?
                    Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки викторин: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

               
            }
        }

        private void StartQuiz_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                int quizId = Convert.ToInt32(button.Tag);

                var quiz = QuizzesListData.FirstOrDefault(q => q.QuizId == quizId);
                if (quiz != null)
                {
                    NavigationService.Navigate(new Quiz(quizId, quiz.Title));
                }
                else
                {
                    MessageBox.Show("Викторина не найдена", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

    }
}

