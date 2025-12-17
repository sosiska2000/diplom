using System.Windows;
using System.Windows.Controls;
using StudentJobApp.Models;

namespace StudentJobApp.Controls
{
    public partial class VacancyCard : UserControl
    {
        public static readonly DependencyProperty VacancyProperty =
        DependencyProperty.Register("Vacancy", typeof(Vacancy), typeof(VacancyCard),
            new PropertyMetadata(null));

        public Vacancy Vacancy
        {
            get { return (Vacancy)GetValue(VacancyProperty); }
            set { SetValue(VacancyProperty, value); }
        }

        public VacancyCard()
        {
            InitializeComponent();
        }
    }
}