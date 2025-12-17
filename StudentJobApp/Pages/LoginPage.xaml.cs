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

namespace StudentJobApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private Frame frame;
        public LoginPage(Frame frame)
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage(frame));
        }
        private void BackButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.Navigate(new StartPage());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
