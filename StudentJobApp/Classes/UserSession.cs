namespace StudentJobApp
{
    public static class UserSession
    {
        public static int? CurrentUserId { get; set; }
        public static string CurrentUserEmail { get; set; }
        public static string CurrentUserRole { get; set; }
        public static string CurrentUserName { get; set; }
        public static string CurrentUserCity { get; set; }

        public static void Clear()
        {
            CurrentUserId = null;
            CurrentUserEmail = null;
            CurrentUserRole = null;
            CurrentUserName = null;
            CurrentUserCity = null;
        }

        public static bool IsLoggedIn => CurrentUserId.HasValue;

        public static bool IsStudent => CurrentUserRole == "Student";
        public static bool IsEmployer => CurrentUserRole == "Employer";
        public static bool IsAdmin => CurrentUserRole == "Admin";
    }

    public class UserInfo
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
    }
}