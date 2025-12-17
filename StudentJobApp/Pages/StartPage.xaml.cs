using System.Windows;
using System.Windows.Controls;

namespace StudentJobApp.Pages
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
        }

        private void StudentLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void StudentRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterRolePage()); // Новая страница выбора роли
        }

        private void EmployerLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void EmployerRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterRolePage()); // Новая страница выбора роли
        }

        private void ViewVacancies_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new VacanciesPage());
        }
    }
}