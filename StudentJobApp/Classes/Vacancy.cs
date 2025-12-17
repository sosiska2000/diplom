using System.Collections.ObjectModel;

namespace StudentJobApp.Models
{
    public class Vacancy
    {
        public string Title { get; set; }
        public string Salary { get; set; }
        public ObservableCollection<string> Requirements { get; set; } = new ObservableCollection<string>();
        public string Company { get; set; }
        public string Location { get; set; }
        public string Icon { get; set; }
        public bool HasRating { get; set; }
        public double Rating { get; set; }
        public int ReviewsCount { get; set; }
        public bool ShowApplyButton { get; set; } = true;
        public bool ShowContactButton { get; set; } = true;
    }
}