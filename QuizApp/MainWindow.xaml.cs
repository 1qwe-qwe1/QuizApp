using QuizApp.Pages;
using System;
using System.Collections.Generic;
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

namespace QuizApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Загружаем стартовую страницу со списком викторин
            // Подписываемся на событие навигации
            FrmMain.Navigated += FrmMain_Navigated;

            // Загружаем стартовую страницу со списком викторин
            FrmMain.Navigate(new ListOfQuizzes());
        }
        private void FrmMain_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            // Этот метод вызывается сразу после навигации
            UpdateHeaderForCurrentPage();
        }
        private void UpdateHeaderForCurrentPage()
        {
            if (FrmMain.Content is Page page)
            {
                if (page is ListOfQuizzes)
                {
                    UpdateHeader("ВИКТОРИНЫ", showBackButton: false, showExitButton: false);
                }
                else if (page is Quiz)
                {
                    UpdateHeader("ПРОХОЖДЕНИЕ ВИКТОРИНЫ", showBackButton: true, showExitButton: true);
                }
                else if (page is CreateQuiz)
                {
                    UpdateHeader("СОЗДАНИЕ ВИКТОРИНЫ", showBackButton: true, showExitButton: false);
                }
                
            }
        }
        private void FrmMain_ContentRendered(object sender, System.EventArgs e)
        {
            // Обновляем шапку при смене страницы
            if (FrmMain.Content is Page page)
            {
                if (page is ListOfQuizzes)
                {
                    UpdateHeader("ВИКТОРИНЫ", showBackButton: false, showExitButton: false);
                }
                else if (page is Quiz)
                {
                    UpdateHeader("ПРОХОЖДЕНИЕ ВИКТОРИНЫ", showBackButton: true, showExitButton: true);
                }
                else if (page is CreateQuiz)
                {
                    UpdateHeader("СОЗДАНИЕ ВИКТОРИНЫ", showBackButton: true, showExitButton: false);
                }
                /*else if (page is ResultsPage)
                {
                    UpdateHeader("РЕЗУЛЬТАТЫ", showBackButton: true, showExitButton: false);
                }*/
            }
        }

        private void UpdateHeader(string title, bool showBackButton = true, bool showExitButton = false)
        {
            txtTitle.Text = title;
            btnBack.Visibility = showBackButton ? Visibility.Visible : Visibility.Collapsed;

            // Показываем/скрываем кнопки в зависимости от страницы
            if (FrmMain.Content is ListOfQuizzes)
            {
                // На главной странице показываем обе кнопки
                btnCreateQuiz.Visibility = Visibility.Visible;
            }
            else
            {
                // На других страницах скрываем кнопки действий
                btnCreateQuiz.Visibility = Visibility.Collapsed;
            }
        }

        private bool IsExitButtonAdded()
        {
            // Проверяем, есть ли уже кнопка "Выход"
            var stackPanel = FindName("ButtonsStackPanel") as StackPanel;
            return stackPanel != null && stackPanel.Children.OfType<Button>().Any(b => b.Name == "btnExitQuiz");
        }

        private void AddExitButton()
        {
            // Находим StackPanel для кнопок
            var stackPanel = FindName("ButtonsStackPanel") as StackPanel;
            if (stackPanel == null)
            {
                // Если нет, создаем новый StackPanel
                var headerGrid = btnBack.Parent as Grid;
                if (headerGrid != null)
                {
                    // Создаем новый StackPanel для кнопок справа
                    var newStackPanel = new StackPanel
                    {
                        Name = "ButtonsStackPanel",
                        Orientation = Orientation.Horizontal,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 10, 0)
                    };

                    // Добавляем его в колонку 2
                    Grid.SetColumn(newStackPanel, 2);
                    headerGrid.Children.Add(newStackPanel);
                    stackPanel = newStackPanel;
                }
            }

            // Добавляем кнопку "Выход"
            var exitButton = new Button
            {
                Name = "btnExitQuiz",
                Content = "Выход",
                Margin = new Thickness(5, 0, 0, 0),
                Width = 100,
                Height = 35,
                Background = System.Windows.Media.Brushes.OrangeRed,
                BorderThickness = new Thickness(0),
                Foreground = System.Windows.Media.Brushes.White,
                FontWeight = FontWeights.SemiBold,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            exitButton.Click += (s, e) =>
            {
                // Подтверждение выхода
                var result = MessageBox.Show("Вы уверены, что хотите выйти? Текущий прогресс будет потерян.",
                    "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    FrmMain.Navigate(new ListOfQuizzes());
                }
            };

            // Добавляем стиль для hover эффекта
            var style = new Style(typeof(Button));
            style.Setters.Add(new Setter(Control.CursorProperty, System.Windows.Input.Cursors.Hand));

            var trigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            trigger.Setters.Add(new Setter(Button.BackgroundProperty, System.Windows.Media.Brushes.DarkRed));
            style.Triggers.Add(trigger);

            exitButton.Style = style;

            // Добавляем кнопку в StackPanel
            stackPanel?.Children.Add(exitButton);
        }

        private void RemoveExitButton()
        {
            var stackPanel = FindName("ButtonsStackPanel") as StackPanel;
            if (stackPanel != null)
            {
                var exitButton = stackPanel.Children.OfType<Button>().FirstOrDefault(b => b.Name == "btnExitQuiz");
                if (exitButton != null)
                {
                    stackPanel.Children.Remove(exitButton);
                }

                // Если StackPanel пустой, удаляем его
                if (stackPanel.Children.Count == 0)
                {
                    var headerGrid = stackPanel.Parent as Grid;
                    headerGrid?.Children.Remove(stackPanel);
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new ListOfQuizzes());
            UpdateHeaderForCurrentPage();
        }

        private void btnCreateQuiz_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new CreateQuiz());
        }

        private void btnViewResults_Click(object sender, RoutedEventArgs e)
        {
           // FrmMain.Navigate(new ResultsPage());
        }

    }
}
