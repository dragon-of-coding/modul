using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;

namespace TodoList
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<TodoItem> _tasks;

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            string text = (_taskEntry.Text ?? "").Trim();
            if (text.Length < 1 || text.Length > 100)
            {
                _errorLabel.Text = "Текст задачи должен содержать от 1 до 100 символов";
                return;
            }

            _tasks.Add(new TodoItem { Text = text, IsDone = false });
            _taskEntry.Text = "";
        }

        // Пример для ПК 1.5 (в сборке не участвует): «плохой» вариант того же метода.
        // Минусы: после отметки элемент заменяется и выбирается заново —
        // выбор теряется, а текст статуса может не обновиться.
        // private void OnDoneClicked(object sender, EventArgs e)
        // {
        //     if (!_isWindows) return;
        //     TodoItem selected = _tasksView.SelectedItem as TodoItem;
        //     if (selected == null) return;
        //     selected.IsDone = true;
        //     int index = _tasks.IndexOf(selected);
        //     _tasks[index] = selected;
        //     _tasksView.SelectedItem = selected;
        // }
        // Хорошо: TodoItem реализует INotifyPropertyChanged, строка обновляется сама.

        private void OnDoneClicked(object sender, EventArgs e)
        {
            if (!_isWindows) return;
            TodoItem selected = _tasksView.SelectedItem as TodoItem;
            if (selected == null) return;

            selected.IsDone = true;
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            TodoItem selected = _tasksView.SelectedItem as TodoItem;
            if (selected == null) return;

            _tasks.Remove(selected);
            _tasksView.SelectedItem = null;
        }
    }
}
