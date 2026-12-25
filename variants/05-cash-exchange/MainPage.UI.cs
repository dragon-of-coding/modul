using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CashExchange
{
    public partial class MainPage : ContentPage
    {
        private Entry _amountEntry;
        private CheckBox[] _checks;
        private Label _resultLabel;
        private Label _remainderLabel;
        private Label _errorLabel;
        private Label _historyLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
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
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star)
                }
            };

            _amountEntry = new Entry { Placeholder = "Сумма, руб." };
            AddRow(layout, _amountEntry, 0);

            _checks = new CheckBox[_denominations.Length];
            HorizontalStackLayout checksRow1 = new HorizontalStackLayout { Spacing = 10 };
            HorizontalStackLayout checksRow2 = new HorizontalStackLayout { Spacing = 10 };
            for (int i = 0; i < _denominations.Length; i++)
            {
                _checks[i] = new CheckBox();
                HorizontalStackLayout item = new HorizontalStackLayout { Spacing = 5 };
                item.Children.Add(_checks[i]);
                item.Children.Add(new Label { Text = _denominations[i].ToString(), VerticalOptions = LayoutOptions.Center });
                if (i < 4) checksRow1.Children.Add(item);
                else checksRow2.Children.Add(item);
            }
            AddRow(layout, checksRow1, 1);
            AddRow(layout, checksRow2, 2);

            Button calculateButton = new Button { Text = "Рассчитать" };
            calculateButton.Clicked += OnCalculateClicked;
            AddRow(layout, calculateButton, 3);

            _resultLabel = new Label();
            AddRow(layout, _resultLabel, 4);

            _remainderLabel = new Label { Text = "Остаток: —" };
            AddRow(layout, _remainderLabel, 5);

            _errorLabel = new Label { TextColor = Colors.Red };
            AddRow(layout, _errorLabel, 6);

            if (_isWindows)
            {
                AddRow(layout, new Label { Text = "История расчётов:" }, 7);
                _historyLabel = new Label();
                ScrollView historyView = new ScrollView { Content = _historyLabel };
                AddRow(layout, historyView, 8);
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
