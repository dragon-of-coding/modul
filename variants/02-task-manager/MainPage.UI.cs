using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace TaskManager
{
    public partial class MainPage : ContentPage
    {
        private Entry _titleEntry;
        private Entry _descEntry;
        private CollectionView _tasksView;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _tasks = new ObservableCollection<TaskItem>();
            BuildUI();
            LoadTasks();
        }

        private void BuildUI()
        {
            Grid layout = new Grid
            {
                RowSpacing = 10,
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star)
                }
            };

            _titleEntry = new Entry { Placeholder = "Заголовок" };
            _descEntry = new Entry { Placeholder = "Описание" };

            Button addButton = new Button { Text = "Добавить задачу" };
            addButton.Clicked += OnAddClicked;

            AddRow(layout, _titleEntry, 0);
            AddRow(layout, _descEntry, 1);
            AddRow(layout, addButton, 2);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 3);

            _tasksView = new CollectionView();
            _tasksView.ItemsSource = _tasks;
            _tasksView.SelectionMode = SelectionMode.None;
            _tasksView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, "DisplayText");
                return label;
            });
            AddRow(layout, _tasksView, 5);

            if (_isWindows)
            {
                _tasksView.SelectionMode = SelectionMode.Single;

                Button doneButton = new Button { Text = "Выполнено" };
                doneButton.Clicked += OnCompleteClicked;

                Button deleteButton = new Button { Text = "Удалить" };
                deleteButton.Clicked += OnDeleteClicked;

                HorizontalStackLayout buttons = new HorizontalStackLayout { Spacing = 10 };
                buttons.Children.Add(doneButton);
                buttons.Children.Add(deleteButton);
                AddRow(layout, buttons, 4);
            }

            Content = layout;
        }

        private void AddRow(Grid grid, View view, int row)
        {
            Grid.SetRow(view, row);
            grid.Children.Add(view);
        }
    }
}
