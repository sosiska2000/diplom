using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJobApp.Classes
{
    public class Student
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string University { get; set; }
        public int? Course { get; set; }
        public string EducationForm { get; set; }
        public bool? IsBudget { get; set; }
        public string About { get; set; }
    }
}
