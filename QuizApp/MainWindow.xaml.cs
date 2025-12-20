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

            FrmMain.Navigated += FrmMain_Navigated;

            FrmMain.Navigate(new ListOfQuizzes());
        }
        private void FrmMain_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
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
      
        private void UpdateHeader(string title, bool showBackButton = true, bool showExitButton = false)
        {
            txtTitle.Text = title;
            btnBack.Visibility = showBackButton ? Visibility.Visible : Visibility.Collapsed;

            if (FrmMain.Content is ListOfQuizzes)
            {
                btnCreateQuiz.Visibility = Visibility.Visible;
            }
            else
            {
                btnCreateQuiz.Visibility = Visibility.Collapsed;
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

        

    }
}
