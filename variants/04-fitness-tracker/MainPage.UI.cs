using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace FitnessTracker
{
    public partial class MainPage : ContentPage
    {
        private Entry _nameEntry;
        private CollectionView _exercisesView;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _exercises = new ObservableCollection<Exercise>();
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

            _nameEntry = new Entry { Placeholder = "Название упражнения" };
            Button addButton = new Button { Text = "Добавить" };
            addButton.Clicked += OnAddClicked;

            AddRow(layout, _nameEntry, 0);
            AddRow(layout, addButton, 1);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 2);

            HorizontalStackLayout buttons = new HorizontalStackLayout { Spacing = 10 };
            Button minusButton = new Button { Text = "−" };
            minusButton.Clicked += OnMinusClicked;
            Button plusButton = new Button { Text = "+" };
            plusButton.Clicked += OnPlusClicked;
            buttons.Children.Add(minusButton);
            buttons.Children.Add(plusButton);

            if (_isWindows)
            {
                Button resetButton = new Button { Text = "Сбросить" };
                resetButton.Clicked += OnResetClicked;
                Button deleteButton = new Button { Text = "Удалить" };
                deleteButton.Clicked += OnDeleteClicked;
                buttons.Children.Add(resetButton);
                buttons.Children.Add(deleteButton);
            }
            AddRow(layout, buttons, 3);

            _exercisesView = new CollectionView { SelectionMode = SelectionMode.Single };
            _exercisesView.ItemsSource = _exercises;
            _exercisesView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, "DisplayText");
                return label;
            });
            AddRow(layout, _exercisesView, 4);

            Content = layout;
        }

        private void AddRow(Grid grid, View view, int row)
        {
            Grid.SetRow(view, row);
            grid.Children.Add(view);
        }
    }
}
