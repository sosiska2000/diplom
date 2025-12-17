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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private Frame frame;

        public RegisterPage(Frame frame)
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
    }
}
