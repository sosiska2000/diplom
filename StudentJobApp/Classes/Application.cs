using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJobApp.Classes
{
    public class Application
    {
        public int Id { get; set; }
        public int VacancyId { get; set; }
        public int StudentId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
