using System;
using System.Windows;
using System.Windows.Controls;
using MySql.Data.MySqlClient;
using StudentJobApp.Classes;

namespace StudentJobApp.Pages
{
    public partial class RegisterEmployerPage : Page
    {
        private DatabaseService _databaseService;

        public RegisterEmployerPage()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();

            Loaded += (s, e) => EmailTextBox.Focus();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                if (RegisterUser())
                {
                    MessageBox.Show("Регистрация успешно завершена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService?.Navigate(new LoginPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            // Проверка email
            string email = EmailTextBox.Text.Trim();
            if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
            {
                MessageBox.Show("Введите корректный email", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                EmailTextBox.Focus();
                return false;
            }

            // Проверка пароля
            string password = PasswordBox.Password;
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                PasswordBox.Focus();
                return false;
            }

            // Проверка подтверждения пароля
            if (password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                ConfirmPasswordBox.Focus();
                return false;
            }

            // Проверка города
            if (string.IsNullOrEmpty(CityTextBox.Text.Trim()))
            {
                MessageBox.Show("Введите город", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                CityTextBox.Focus();
                return false;
            }

            // Проверка названия компании
            if (string.IsNullOrEmpty(CompanyNameTextBox.Text.Trim()))
            {
                MessageBox.Show("Введите название компании", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                CompanyNameTextBox.Focus();
                return false;
            }

            return true;
        }

        private bool RegisterUser()
        {
            using (var connection = _databaseService.GetConnection())
            {
                connection.Open();

                // Проверка email
                string checkEmailQuery = "SELECT COUNT(*) FROM users WHERE email = @email";
                using (var checkCommand = new MySqlCommand(checkEmailQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@email", EmailTextBox.Text.Trim());
                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Пользователь с таким email уже существует", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }
                }

                // Добавление пользователя
                string insertUserQuery = @"
                    INSERT INTO users (email, password_hash, phone, city, role)
                    VALUES (@email, @password, @phone, @city, 'Employer');
                    SELECT LAST_INSERT_ID();";

                int userId = 0;
                using (var userCommand = new MySqlCommand(insertUserQuery, connection))
                {
                    userCommand.Parameters.AddWithValue("@email", EmailTextBox.Text.Trim());
                    userCommand.Parameters.AddWithValue("@password", PasswordBox.Password);
                    userCommand.Parameters.AddWithValue("@phone", PhoneTextBox.Text.Trim());
                    userCommand.Parameters.AddWithValue("@city", CityTextBox.Text.Trim());

                    userId = Convert.ToInt32(userCommand.ExecuteScalar());
                }

                // Добавление информации о работодателе
                if (userId > 0)
                {
                    string insertEmployerQuery = @"
                        INSERT INTO employers (user_id, company_name, description)
                        VALUES (@user_id, @company_name, @description)";

                    using (var employerCommand = new MySqlCommand(insertEmployerQuery, connection))
                    {
                        employerCommand.Parameters.AddWithValue("@user_id", userId);
                        employerCommand.Parameters.AddWithValue("@company_name", CompanyNameTextBox.Text.Trim());
                        employerCommand.Parameters.AddWithValue("@description", CompanyDescriptionTextBox.Text.Trim());
                        employerCommand.ExecuteNonQuery();
                    }
                }

                return userId > 0;
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterRolePage());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }
    }
}