using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace FitnessTracker
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Exercise> _exercises;

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            string name = (_nameEntry.Text ?? "").Trim();
            if (name.Length == 0)
            {
                _errorLabel.Text = "Введите название упражнения";
                return;
            }

            foreach (Exercise exercise in _exercises)
            {
                if (string.Equals(exercise.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    _errorLabel.Text = "Упражнение с таким названием уже есть";
                    return;
                }
            }

            _exercises.Add(new Exercise { Name = name, Count = 0 });
            _nameEntry.Text = "";
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: элемент заменяется в ObservableCollection и заново выбирается —
        // выбор в CollectionView сбрасывается, строка не обновляется, счётчик «застревает».
        // private void OnPlusClicked(object sender, EventArgs e)
        // {
        //     Exercise selected = _exercisesView.SelectedItem as Exercise;
        //     if (selected == null) return;
        //     selected.Count++;
        //     int index = _exercises.IndexOf(selected);
        //     _exercises[index] = selected;
        //     _exercisesView.SelectedItem = selected;
        // }
        // Хорошо: Exercise реализует INotifyPropertyChanged, строка обновляется точечно,
        // выбор не теряется, пересоздавать элемент не нужно.

        private void OnPlusClicked(object sender, EventArgs e)
        {
            Exercise selected = _exercisesView.SelectedItem as Exercise;
            if (selected == null) return;

            selected.Count++;
        }

        private void OnMinusClicked(object sender, EventArgs e)
        {
            Exercise selected = _exercisesView.SelectedItem as Exercise;
            if (selected == null) return;
            if (selected.Count == 0) return;

            selected.Count--;
        }

        private void OnResetClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            Exercise selected = _exercisesView.SelectedItem as Exercise;
            if (selected == null) return;

            selected.Count = 0;
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            Exercise selected = _exercisesView.SelectedItem as Exercise;
            if (selected == null) return;

            _exercises.Remove(selected);
            _exercisesView.SelectedItem = null;
        }
    }
}
