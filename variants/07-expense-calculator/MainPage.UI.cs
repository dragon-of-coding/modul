using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace ExpenseCalculator
{
    public partial class MainPage : ContentPage
    {
        private Entry _amountEntry;
        private Picker _categoryPicker;
        private DatePicker _datePicker;
        private Entry _descriptionEntry;
        private CollectionView _expensesView;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _expenses = new ObservableCollection<Expense>();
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
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star)
                }
            };

            _amountEntry = new Entry { Placeholder = "Сумма" };
            _categoryPicker = new Picker { Title = "Категория" };
            _categoryPicker.ItemsSource = _categories;
            _datePicker = new DatePicker();
            _datePicker.Date = DateTime.Today;
            _descriptionEntry = new Entry { Placeholder = "Описание" };

            Button addButton = new Button { Text = "Добавить" };
            addButton.Clicked += OnAddClicked;

            AddRow(layout, _amountEntry, 0);
            AddRow(layout, _categoryPicker, 1);
            AddRow(layout, _datePicker, 2);
            AddRow(layout, _descriptionEntry, 3);
            AddRow(layout, addButton, 4);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 5);

            _expensesView = new CollectionView { SelectionMode = SelectionMode.None };
            _expensesView.ItemsSource = _expenses;
            _expensesView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, "DisplayText");
                return label;
            });
            AddRow(layout, _expensesView, 7);

            if (_isWindows)
            {
                _expensesView.SelectionMode = SelectionMode.Single;

                Button deleteButton = new Button { Text = "Удалить" };
                deleteButton.Clicked += OnDeleteClicked;
                AddRow(layout, deleteButton, 6);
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
