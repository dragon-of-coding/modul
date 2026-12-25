using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace TaskManager
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<TaskItem> _tasks;

        private string GetFilePath()
        {
            return Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            _errorLabel.Text = "";
            if (string.IsNullOrWhiteSpace(_titleEntry.Text))
            {
                _errorLabel.Text = "Введите заголовок задачи";
                return;
            }

            TaskItem item = new TaskItem
            {
                Title = _titleEntry.Text.Trim(),
                Description = _descEntry.Text == null ? "" : _descEntry.Text.Trim(),
                IsCompleted = false
            };

            _tasks.Add(item);
            _titleEntry.Text = "";
            _descEntry.Text = "";
            SaveTasks();
        }

        private void OnCompleteClicked(object sender, EventArgs e)
        {
            TaskItem selected = _tasksView.SelectedItem as TaskItem;
            if (selected == null) return;

            selected.IsCompleted = true;
            SaveTasks();
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            TaskItem selected = _tasksView.SelectedItem as TaskItem;
            if (selected == null) return;

            _tasks.Remove(selected);
            _tasksView.SelectedItem = null;
            SaveTasks();
        }

        private void SaveTasks()
        {
            try
            {
                string json = JsonSerializer.Serialize(_tasks);
                File.WriteAllText(GetFilePath(), json);
            }
            catch (Exception ex)
            {
                _errorLabel.Text = "Ошибка записи: " + ex.Message;
            }
        }

        private void LoadTasks()
        {
            try
            {
                string path = GetFilePath();
                if (!File.Exists(path)) return;

                string json = File.ReadAllText(path);
                ObservableCollection<TaskItem> loaded = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json);
                if (loaded == null) return;
                foreach (TaskItem item in loaded)
                {
                    _tasks.Add(item);
                }
            }
            catch (Exception ex)
            {
                _errorLabel.Text = "Ошибка чтения: " + ex.Message;
            }
        }
    }
}
