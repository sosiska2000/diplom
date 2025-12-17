using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentJobApp.Classes
{
    public class StudentSchedule
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string DayOfWeek { get; set; }
        public string Subject { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }

}
