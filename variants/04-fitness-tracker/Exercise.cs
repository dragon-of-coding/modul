using System.ComponentModel;

namespace FitnessTracker
{
    public class Exercise : INotifyPropertyChanged
    {
        private int _count;

        public string Name { get; set; }

        public int Count
        {
            get { return _count; }
            set
            {
                _count = value;
                OnPropertyChanged("DisplayText");
            }
        }

        public string DisplayText
        {
            get { return Name + ": " + Count; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
