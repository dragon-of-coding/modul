using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace TodoList
{
    public partial class MainPage : ContentPage
    {
        private Entry _taskEntry;
        private CollectionView _tasksView;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _tasks = new ObservableCollection<TodoItem>();
            BuildUI();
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
                    new RowDefinition(GridLength.Star)
                }
            };

            _taskEntry = new Entry { Placeholder = "Введите задачу" };
            Button addButton = new Button { Text = "Добавить" };
            addButton.Clicked += OnAddClicked;

            AddRow(layout, _taskEntry, 0);
            AddRow(layout, addButton, 1);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 2);

            HorizontalStackLayout buttons = new HorizontalStackLayout { Spacing = 10 };
            Button deleteButton = new Button { Text = "Удалить" };
            deleteButton.Clicked += OnDeleteClicked;
            buttons.Children.Add(deleteButton);

            if (_isWindows)
            {
                Button doneButton = new Button { Text = "Отметить как выполненную" };
                doneButton.Clicked += OnDoneClicked;
                buttons.Children.Add(doneButton);
            }
            AddRow(layout, buttons, 3);

            _tasksView = new CollectionView { SelectionMode = SelectionMode.Single };
            _tasksView.ItemsSource = _tasks;
            _tasksView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, _isWindows ? "DisplayText" : "Text");
                return label;
            });
            AddRow(layout, _tasksView, 4);

            Content = layout;
        }

        private void AddRow(Grid grid, View view, int row)
        {
            Grid.SetRow(view, row);
            grid.Children.Add(view);
        }
    }
}
