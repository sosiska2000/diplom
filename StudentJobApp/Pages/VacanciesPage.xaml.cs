using System.Collections.ObjectModel;
using System.Windows.Controls;
using StudentJobApp.Models;

namespace StudentJobApp.Pages
{
    public partial class VacanciesPage : Page
    {
        Frame frame;
        public ObservableCollection<Vacancy> Vacancies { get; set; }

        public VacanciesPage()
        {
            InitializeComponent();
            LoadVacancies();
            this.DataContext = this;
        }

        private void LoadVacancies()
        {
            Vacancies = new ObservableCollection<Vacancy>
            {
                new Vacancy
                {
                    Title = "Продавец-консультант",
                    Salary = "50 000 – 80 000 ₽ за месяц, на руки",
                    Requirements = new ObservableCollection<string>
                    {
                        "Без опыта",
                        "Выплаты: два раза в месяц"
                    },
                    Company = "Электронные Компоненты",
                    Location = "Пермь, р-н Ленинский",
                    ShowApplyButton = true,
                    ShowContactButton = true
                },
                new Vacancy
                {
                    
                    Title = "Специалист в колл-центр в Золотое Яблоко",
                    Salary = "от 46 000 ₽ за месяц, на руки",
                    Requirements = new ObservableCollection<string>
                    {
                        "Без опыта",
                        "Можно удалённо",
                        "Выплаты: два раза в месяц"
                    },
                    Company = "Бьюти-ретейлер Золотое Яблоко",
                    Location = "Пермь",
                    HasRating = true,
                    Rating = 3.9,
                    ReviewsCount = 570,
                    ShowApplyButton = true,
                    ShowContactButton = false
                }
                // Добавьте здесь больше вакансий по мере необходимости
            };
        }
    }
}