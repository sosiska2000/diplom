using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using StudentJobApp.Classes;

namespace StudentJobApp.Pages
{
    public partial class RegisterStudentPage : Page
    {
        private DatabaseService _databaseService;

        public RegisterStudentPage()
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

            // Проверка ФИО
            if (string.IsNullOrEmpty(FullNameTextBox.Text.Trim()))
            {
                MessageBox.Show("Введите ФИО", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                FullNameTextBox.Focus();
                return false;
            }

            // Проверка учебного заведения
            if (string.IsNullOrEmpty(UniversityTextBox.Text.Trim()))
            {
                MessageBox.Show("Введите учебное заведение", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                UniversityTextBox.Focus();
                return false;
            }

            // Проверка курса
            if (string.IsNullOrEmpty(CourseTextBox.Text.Trim()) ||
                !int.TryParse(CourseTextBox.Text, out int course) ||
                course < 1 || course > 6)
            {
                MessageBox.Show("Введите корректный курс (1-6)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                CourseTextBox.Focus();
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
                    VALUES (@email, @password, @phone, @city, 'Student');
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

                // Добавление информации о студенте
                if (userId > 0)
                {
                    string insertStudentQuery = @"
                        INSERT INTO students (user_id, full_name, university, course, education_form, is_budget)
                        VALUES (@user_id, @full_name, @university, @course, @education_form, @is_budget)";

                    using (var studentCommand = new MySqlCommand(insertStudentQuery, connection))
                    {
                        studentCommand.Parameters.AddWithValue("@user_id", userId);
                        studentCommand.Parameters.AddWithValue("@full_name", FullNameTextBox.Text.Trim());
                        studentCommand.Parameters.AddWithValue("@university", UniversityTextBox.Text.Trim());
                        studentCommand.Parameters.AddWithValue("@course", Convert.ToInt32(CourseTextBox.Text));
                        studentCommand.Parameters.AddWithValue("@education_form",
                            (EducationFormComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Очная");
                        studentCommand.Parameters.AddWithValue("@is_budget",
                            (BudgetComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() == "Бюджет" ? 1 : 0);
                        studentCommand.ExecuteNonQuery();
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

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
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