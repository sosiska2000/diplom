using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJobApp.Classes
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
