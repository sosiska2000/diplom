using System.Windows;
using System.Windows.Controls;

namespace StudentJobApp.Pages
{
    public partial class RegisterRolePage : Page
    {
        public RegisterRolePage()
        {
            InitializeComponent();
        }

        private void StudentRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterStudentPage());
        }

        private void EmployerRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterEmployerPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StartPage());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}