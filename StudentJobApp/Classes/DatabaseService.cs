using MySql.Data.MySqlClient;
using StudentJobApp.Models;
using System.Collections.ObjectModel;
using System;

namespace StudentJobApp.Classes
{
    public class DatabaseService
    {
        private string connectionString =
            "server=127.0.0.1;port=3306;database=StudJob;user=root;password=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public ObservableCollection<Vacancy> GetVacanciesFromDatabase()
        {
            var vacancies = new ObservableCollection<Vacancy>();

            using (var connection = GetConnection())
            {
                try
                {
                    connection.Open();

                    // Теперь получаем зарплату из базы данных
                    string query = @"
                        SELECT 
                            v.id,
                            v.title,
                            v.description,
                            v.salary,
                            v.employment_type,
                            v.city,
                            v.created_at,
                            e.company_name
                        FROM vacancies v
                        JOIN employers e ON v.employer_id = e.user_id
                        ORDER BY v.created_at DESC";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var vacancy = new Vacancy
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Title = reader["title"]?.ToString() ?? "Без названия",
                                Company = reader["company_name"]?.ToString() ?? "Компания не указана",
                                Location = reader["city"]?.ToString() ?? "Город не указан",
                                Salary = reader["salary"]?.ToString() ?? GenerateDefaultSalary(),
                                Requirements = GetRequirementsFromDescription(reader["description"]?.ToString())
                            };

                            vacancies.Add(vacancy);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке вакансий: {ex.Message}");
                    return GetDefaultVacancies();
                }
            }

            return vacancies;
        }

        private ObservableCollection<string> GetRequirementsFromDescription(string description)
        {
            var requirements = new ObservableCollection<string>();

            if (!string.IsNullOrEmpty(description))
            {
                var sentences = description.Split('.', '!', '?');
                foreach (var sentence in sentences)
                {
                    var trimmed = sentence.Trim();
                    if (!string.IsNullOrEmpty(trimmed) && trimmed.Length > 10)
                    {
                        requirements.Add(trimmed);
                        if (requirements.Count >= 3) break;
                    }
                }
            }

            if (requirements.Count == 0)
            {
                requirements.Add("Без опыта");
                requirements.Add("Гибкий график");
            }

            return requirements;
        }

        private string GenerateDefaultSalary()
        {
            var random = new Random();
            int min = random.Next(30, 70) * 1000;
            int max = min + random.Next(10, 40) * 1000;
            return $"{min:N0} – {max:N0} ₽ за месяц, на руки";
        }

        private ObservableCollection<Vacancy> GetDefaultVacancies()
        {
            return new ObservableCollection<Vacancy>
            {
                new Vacancy
                {
                    Title = "Тестовая вакансия",
                    Salary = "50 000 – 80 000 ₽",
                    Requirements = new ObservableCollection<string> { "Без опыта", "Гибкий график" },
                    Company = "Тестовая компания",
                    Location = "Москва"
                }
            };
        }
    }
}