using System.ComponentModel;

namespace TaskManager
{
    public class TaskItem : INotifyPropertyChanged
    {
        private bool _isCompleted;

        public string Title { get; set; }
        public string Description { get; set; }

        public bool IsCompleted
        {
            get { return _isCompleted; }
            set
            {
                _isCompleted = value;
                OnPropertyChanged("DisplayText");
            }
        }

        public string DisplayText
        {
            get
            {
                string status = IsCompleted ? "[Выполнена]" : "[Не выполнена]";
                return $"{status} {Title} — {Description}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
