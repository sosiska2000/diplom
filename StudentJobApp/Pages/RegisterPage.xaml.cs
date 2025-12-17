using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using StudentJobApp.Classes;

namespace StudentJobApp.Pages
{
    public partial class RegisterPage : Page
    {
        private string _role;

        public RegisterPage(string role)
        {
            InitializeComponent();
            _role = role;

            // Настраиваем интерфейс в зависимости от роли
            InitializeRoleUI();

            // Установка фокуса на первое поле
            Loaded += (s, e) => EmailTextBox.Focus();
        }

        private void InitializeRoleUI()
        {
            if (_role == "Student")
            {
                RoleTextBlock.Text = "Регистрация как студент";
                StudentFieldsPanel.Visibility = Visibility.Visible;
                EmployerFieldsPanel.Visibility = Visibility.Collapsed;
            }
            else if (_role == "Employer")
            {
                RoleTextBlock.Text = "Регистрация как работодатель";
                StudentFieldsPanel.Visibility = Visibility.Collapsed;
                EmployerFieldsPanel.Visibility = Visibility.Visible;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (!ValidateForm())
                return;

            try
            {
                // Регистрация пользователя
                if (RegisterUser())
                {
                    MessageBox.Show("Регистрация успешно завершена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Автоматический вход или переход на страницу входа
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
                ShowError("Введите корректный email", EmailTextBox);
                return false;
            }

            // Проверка пароля
            string password = PasswordBox.Password;
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов", PasswordBox);
                return false;
            }

            // Проверка подтверждения пароля
            if (password != ConfirmPasswordBox.Password)
            {
                ShowError("Пароли не совпадают", ConfirmPasswordBox);
                return false;
            }

            // Проверка города
            if (string.IsNullOrEmpty(CityTextBox.Text.Trim()))
            {
                ShowError("Введите город", CityTextBox);
                return false;
            }

            // Проверка дополнительных полей в зависимости от роли
            if (_role == "Student")
            {
                if (string.IsNullOrEmpty(FullNameTextBox.Text.Trim()))
                {
                    ShowError("Введите ФИО", FullNameTextBox);
                    return false;
                }

                if (string.IsNullOrEmpty(UniversityTextBox.Text.Trim()))
                {
                    ShowError("Введите учебное заведение", UniversityTextBox);
                    return false;
                }

                if (string.IsNullOrEmpty(CourseTextBox.Text.Trim()) ||
                    !int.TryParse(CourseTextBox.Text, out int course) ||
                    course < 1 || course > 6)
                {
                    ShowError("Введите корректный курс (1-6)", CourseTextBox);
                    return false;
                }
            }
            else if (_role == "Employer")
            {
                if (string.IsNullOrEmpty(CompanyNameTextBox.Text.Trim()))
                {
                    ShowError("Введите название компании", CompanyNameTextBox);
                    return false;
                }
            }

            return true;
        }

        private bool RegisterUser()
        {
            using (var connection = new DatabaseService().GetConnection())
            {
                connection.Open();

                // Проверка, существует ли email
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
                    VALUES (@email, @password, @phone, @city, @role);
                    SELECT LAST_INSERT_ID();";

                int userId = 0;
                using (var userCommand = new MySqlCommand(insertUserQuery, connection))
                {
                    userCommand.Parameters.AddWithValue("@email", EmailTextBox.Text.Trim());
                    userCommand.Parameters.AddWithValue("@password", PasswordBox.Password); // В реальном приложении хэшируйте пароль!
                    userCommand.Parameters.AddWithValue("@phone", PhoneTextBox.Text.Trim());
                    userCommand.Parameters.AddWithValue("@city", CityTextBox.Text.Trim());
                    userCommand.Parameters.AddWithValue("@role", _role == "Student" ? "Student" : "Employer");

                    userId = Convert.ToInt32(userCommand.ExecuteScalar());
                }

                // Добавление дополнительных данных в зависимости от роли
                if (_role == "Student" && userId > 0)
                {
                    string insertStudentQuery = @"
                        INSERT INTO students (user_id, full_name, university, course)
                        VALUES (@user_id, @full_name, @university, @course)";

                    using (var studentCommand = new MySqlCommand(insertStudentQuery, connection))
                    {
                        studentCommand.Parameters.AddWithValue("@user_id", userId);
                        studentCommand.Parameters.AddWithValue("@full_name", FullNameTextBox.Text.Trim());
                        studentCommand.Parameters.AddWithValue("@university", UniversityTextBox.Text.Trim());
                        studentCommand.Parameters.AddWithValue("@course", Convert.ToInt32(CourseTextBox.Text));
                        studentCommand.ExecuteNonQuery();
                    }
                }
                else if (_role == "Employer" && userId > 0)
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

        private void ShowError(string message, Control control)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            control.Focus();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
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