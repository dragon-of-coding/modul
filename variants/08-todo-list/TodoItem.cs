using System.ComponentModel;

namespace TodoList
{
    public class TodoItem : INotifyPropertyChanged
    {
        private bool _isDone;

        public string Text { get; set; }

        public bool IsDone
        {
            get { return _isDone; }
            set
            {
                _isDone = value;
                OnPropertyChanged("DisplayText");
            }
        }

        public string DisplayText
        {
            get { return (IsDone ? "[Выполнена] " : "[Не выполнена] ") + Text; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
