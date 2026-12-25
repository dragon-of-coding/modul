using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace ReaderCard
{
    public partial class MainPage : ContentPage
    {
        private Entry _titleEntry;
        private Entry _readerEntry;
        private DatePicker _issuePicker;
        private Entry _termEntry;
        private CollectionView _recordsView;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            _records = new ObservableCollection<ReaderRecord>();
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

            _titleEntry = new Entry { Placeholder = "Название книги" };
            _readerEntry = new Entry { Placeholder = "ФИО читателя" };
            _issuePicker = new DatePicker();
            _issuePicker.Date = DateTime.Today;

            Button addButton = new Button { Text = "Добавить выдачу" };
            addButton.Clicked += OnAddClicked;

            AddRow(layout, _titleEntry, 0);
            AddRow(layout, _readerEntry, 1);
            AddRow(layout, _issuePicker, 2);

            if (_isWindows)
            {
                _termEntry = new Entry { Placeholder = "Срок возврата (дней)", Text = "14" };
                AddRow(layout, _termEntry, 3);

                Button clearButton = new Button { Text = "Очистить" };
                clearButton.Clicked += OnClearClicked;
                AddRow(layout, clearButton, 5);
            }

            AddRow(layout, addButton, 4);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 6);

            _recordsView = new CollectionView { SelectionMode = SelectionMode.None };
            _recordsView.ItemsSource = _records;
            _recordsView.ItemTemplate = new DataTemplate(() =>
            {
                Label label = new Label();
                label.SetBinding(Label.TextProperty, "DisplayText");
                return label;
            });
            AddRow(layout, _recordsView, 7);

            Content = layout;
        }

        private void AddRow(Grid grid, View view, int row)
        {
            Grid.SetRow(view, row);
            grid.Children.Add(view);
        }
    }
}
