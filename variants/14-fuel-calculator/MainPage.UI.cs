using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace FuelCalculator
{
    public partial class MainPage : ContentPage
    {
        private Entry _distanceEntry;
        private Entry _fuelEntry;
        private Entry _priceEntry;
        private Label _consumptionLabel;
        private Label _tripCostLabel;
        private Label _perKmLabel;
        private Label _errorLabel;
        private bool _isWindows;

        public MainPage()
        {
            _isWindows = DeviceInfo.Platform == DevicePlatform.WinUI;
            BuildUI();
        }

        private void BuildUI()
        {
            VerticalStackLayout layout = new VerticalStackLayout { Spacing = 10 };

            _distanceEntry = new Entry { Placeholder = "Расстояние (км)" };
            _fuelEntry = new Entry { Placeholder = "Топливо (л)" };
            _consumptionLabel = new Label { Text = "Расход (л/100 км): —" };
            _errorLabel = new Label { TextColor = Colors.Red };

            Button calculateButton = new Button { Text = "Рассчитать" };
            calculateButton.Clicked += OnCalculateClicked;

            layout.Children.Add(_distanceEntry);
            layout.Children.Add(_fuelEntry);

            if (_isWindows)
            {
                _priceEntry = new Entry { Placeholder = "Цена топлива (руб./л)" };
                layout.Children.Add(_priceEntry);
            }

            layout.Children.Add(calculateButton);
            layout.Children.Add(_consumptionLabel);

            if (_isWindows)
            {
                _tripCostLabel = new Label { Text = "Стоимость поездки: —" };
                _perKmLabel = new Label { Text = "Стоимость 1 км: —" };
                layout.Children.Add(_tripCostLabel);
                layout.Children.Add(_perKmLabel);

                Button clearButton = new Button { Text = "Очистить" };
                clearButton.Clicked += OnClearClicked;
                layout.Children.Add(clearButton);
            }

            layout.Children.Add(_errorLabel);
            Content = layout;
        }
    }
}
