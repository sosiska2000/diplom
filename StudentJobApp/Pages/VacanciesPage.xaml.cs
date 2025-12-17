using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows;
using StudentJobApp.Models;
using StudentJobApp.Classes;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StudentJobApp.Pages
{
    public partial class VacanciesPage : Page, INotifyPropertyChanged
    {
        private ObservableCollection<Vacancy> _vacancies;
        public ObservableCollection<Vacancy> Vacancies
        {
            get => _vacancies;
            set
            {
                _vacancies = value;
                OnPropertyChanged();
            }
        }

        private DatabaseService _databaseService;

        public VacanciesPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();

            // Устанавливаем DataContext
            this.DataContext = this;

            // Загружаем вакансии
            LoadVacanciesFromDatabase();
        }

        private async void LoadVacanciesFromDatabase()
        {
            // Можно использовать async/await для асинхронной загрузки
            await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
            {
                try
                {
                    Vacancies = _databaseService.GetVacanciesFromDatabase();

                    // Проверяем, есть ли данные
                    if (Vacancies.Count == 0)
                    {
                        // Если нет вакансий в БД, показываем сообщение
                        ShowNoVacanciesMessage();
                    }
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки вакансий: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);

                    // Загружаем тестовые данные в случае ошибки
                    LoadTestVacancies();
                }
            });
        }

        private void LoadTestVacancies()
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
                    Title = "Стажёр C# разработчик",
                    Salary = "40 000 – 60 000 ₽ за месяц",
                    Requirements = new ObservableCollection<string>
                    {
                        "Базовые знания C#",
                        "Готовность обучаться",
                        "Наличие портфолио"
                    },
                    Company = "ООО ТехСофт",
                    Location = "Пермь",
                    ShowApplyButton = true,
                    ShowContactButton = false
                }
            };
        }

        private void ShowNoVacanciesMessage()
        {
            // Создаем сообщение, если вакансий нет
            var textBlock = new TextBlock
            {
                Text = "Вакансий пока нет. Проверьте позже!",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 16,
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(0, 50, 0, 0)
            };

            // Добавляем сообщение в StackPanel
            if (VacanciesList.Parent is StackPanel parentPanel)
            {
                parentPanel.Children.Add(textBlock);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}