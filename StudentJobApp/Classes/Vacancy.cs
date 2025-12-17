using System.Collections.ObjectModel;
using System.ComponentModel;

namespace StudentJobApp.Models
{
    public class Vacancy : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        private string _salary;
        public string Salary
        {
            get => _salary;
            set
            {
                _salary = value;
                OnPropertyChanged(nameof(Salary));
            }
        }

        private ObservableCollection<string> _requirements = new ObservableCollection<string>();
        public ObservableCollection<string> Requirements
        {
            get => _requirements;
            set
            {
                _requirements = value;
                OnPropertyChanged(nameof(Requirements));
            }
        }

        private string _company;
        public string Company
        {
            get => _company;
            set
            {
                _company = value;
                OnPropertyChanged(nameof(Company));
            }
        }

        private string _location;
        public string Location
        {
            get => _location;
            set
            {
                _location = value;
                OnPropertyChanged(nameof(Location));
            }
        }

        private bool _showApplyButton = true;
        public bool ShowApplyButton
        {
            get => _showApplyButton;
            set
            {
                _showApplyButton = value;
                OnPropertyChanged(nameof(ShowApplyButton));
            }
        }

        private bool _showContactButton = true;
        public bool ShowContactButton
        {
            get => _showContactButton;
            set
            {
                _showContactButton = value;
                OnPropertyChanged(nameof(ShowContactButton));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}