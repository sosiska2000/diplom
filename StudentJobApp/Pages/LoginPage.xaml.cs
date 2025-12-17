using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MySql.Data.MySqlClient;
using StudentJobApp.Classes;

namespace StudentJobApp.Pages
{
    public partial class LoginPage : Page
    {
        private DatabaseService _databaseService;

        public LoginPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();

            Loaded += (s, e) => EmailTextBox.Focus();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterRolePage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new StartPage());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валидация
            if (string.IsNullOrEmpty(email))
            {
                ShowError("Введите email");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Введите пароль");
                return;
            }

            try
            {
                // Проверка пользователя в базе данных
                var (success, userInfo) = AuthenticateUser(email, password);

                if (success && userInfo != null)
                {
                    ShowSuccess("Вход выполнен успешно!");

                    // Сохраняем информацию о пользователе
                    UserSession.CurrentUserId = userInfo.Id;
                    UserSession.CurrentUserEmail = userInfo.Email;
                    UserSession.CurrentUserRole = userInfo.Role;
                    UserSession.CurrentUserName = userInfo.Name;
                    UserSession.CurrentUserCity = userInfo.City;

                    // Переход в зависимости от роли
                    NavigateByRole(userInfo.Role);
                }
                else
                {
                    ShowError("Неверный email или пароль");
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
            }
        }

        private (bool success, UserInfo userInfo) AuthenticateUser(string email, string password)
        {
            using (var connection = _databaseService.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT u.id, u.email, u.role, u.city,
                           s.full_name as student_name,
                           e.company_name as employer_name
                    FROM users u
                    LEFT JOIN students s ON u.id = s.user_id
                    LEFT JOIN employers e ON u.id = e.user_id
                    WHERE u.email = @email AND u.password_hash = @password";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@email", email);
                    command.Parameters.AddWithValue("@password", password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var userInfo = new UserInfo
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Email = reader["email"].ToString(),
                                Role = reader["role"].ToString(),
                                City = reader["city"]?.ToString() ?? "",
                                Name = reader["role"].ToString() == "Student"
                                    ? reader["student_name"]?.ToString()
                                    : reader["employer_name"]?.ToString() ?? ""
                            };
                            return (true, userInfo);
                        }
                    }
                }
            }

            return (false, null);
        }

        private void NavigateByRole(string role)
        {
            switch (role)
            {
                case "Student":
                    NavigationService?.Navigate(new VacanciesPage());
                    break;
                case "Employer":
                    NavigationService?.Navigate(new VacanciesPage());
                    break;
                case "Admin":
                    NavigationService?.Navigate(new VacanciesPage());
                    break;
                default:
                    NavigationService?.Navigate(new VacanciesPage());
                    break;
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}